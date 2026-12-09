using System.Windows.Forms.Automation;

namespace WinFormsApp1
{
    public partial class Form1
    {
        private TabPage CreateExerciseTab()
        {
            var tab = new TabPage("Дасгал")
            {
                BackColor = AppTheme.Background,
                Padding = new Padding(14)
            };
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                Padding = new Padding(16),
                ColumnCount = 3,
                RowCount = 6
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int row = 2; row < card.RowCount; row++)
            {
                card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            var progress = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.None,
                BackColor = AppTheme.Tint,
                Padding = new Padding(12, 4, 12, 4)
            };
            var prompt = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Malgun Gothic", 31, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };
            var instruction = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Text = "Зөв утгыг сонгоорой",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppTheme.Muted,
                Margin = new Padding(0, 0, 0, 8)
            };
            var choices = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            choices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var feedback = new Label
            {
                Dock = DockStyle.Fill,
                Height = 46,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                AccessibleRole = AccessibleRole.StaticText,
                LiveSetting = AutomationLiveSetting.Polite
            };
            Button advance = AppTheme.CreateButton("Дараах", primary: true);
            advance.Anchor = AnchorStyles.None;

            card.Controls.Add(progress, 1, 0);
            card.Controls.Add(prompt, 0, 1);
            card.SetColumnSpan(prompt, 3);
            card.Controls.Add(instruction, 1, 2);
            card.Controls.Add(choices, 1, 3);
            card.Controls.Add(feedback, 1, 4);
            card.Controls.Add(advance, 1, 5);
            tab.Controls.Add(card);

            List<ExerciseQuestion> round = [];
            int position = 0;
            int score = 0;
            bool answered = false;
            var options = new Button[3];
            for (int i = 0; i < options.Length; i++)
            {
                Button option = AppTheme.CreateButton("");
                option.AutoSize = false;
                option.AutoEllipsis = true;
                option.Dock = DockStyle.Fill;
                option.Height = 38;
                option.UseMnemonic = false;
                int choiceIndex = i;
                option.Click += (_, _) => CheckAnswer(choiceIndex);
                options[i] = option;
                choices.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                choices.Controls.Add(option, 0, i);
            }

            advance.Click += (_, _) =>
            {
                if (position == round.Count)
                {
                    StartRound();
                }
                else if (answered)
                {
                    position++;
                    ShowQuestion();
                }

                if (position < round.Count)
                {
                    options[0].Focus();
                }
            };
            words.ListChanged += (_, _) => StartRound();
            StartRound();
            return tab;

            void StartRound()
            {
                round = CreateExerciseRound(words);
                position = 0;
                score = 0;
                ShowQuestion();
            }

            void ShowQuestion()
            {
                answered = false;
                feedback.Text = "";
                bool hasQuestion = position < round.Count;
                choices.Visible = instruction.Visible = hasQuestion;
                progress.Visible = advance.Visible = round.Count > 0;
                advance.Enabled = !hasQuestion;
                advance.Text = hasQuestion ? "Дараах" : "Дахин тоглох";

                if (!hasQuestion)
                {
                    progress.Text = "Дасгал дууслаа";
                    prompt.Text = round.Count == 0 ? "Үг нэмээрэй" : $"{score} / {round.Count}";
                    feedback.ForeColor = AppTheme.Muted;
                    feedback.Text = round.Count == 0
                        ? "Дасгалд өөр өөр утгатай дор хаяж хоёр солонгос үг хэрэгтэй."
                        : "Зөв хариулсан тоо";
                    return;
                }

                ExerciseQuestion question = round[position];
                progress.Text = $"{position + 1} / {round.Count}";
                prompt.Text = question.Korean;
                for (int i = 0; i < options.Length; i++)
                {
                    options[i].Visible = i < question.Choices.Length;
                    options[i].Enabled = true;
                    options[i].Text = i < question.Choices.Length ? question.Choices[i] : "";
                }
            }

            void CheckAnswer(int choiceIndex)
            {
                if (answered || position >= round.Count)
                {
                    return;
                }

                ExerciseQuestion question = round[position];
                bool correct = question.Choices[choiceIndex] == question.Meaning;
                if (correct)
                {
                    score++;
                }

                answered = true;
                advance.Enabled = true;
                advance.Text = position + 1 == round.Count ? "Дүн харах" : "Дараах";
                advance.Focus();
                foreach (Button option in options)
                {
                    option.Enabled = false;
                }

                feedback.ForeColor = correct ? AppTheme.Accent : AppTheme.Danger;
                feedback.Text = correct ? "Зөв байна!" : $"Зөв хариулт — {question.Meaning}";
            }
        }

        private static List<ExerciseQuestion> CreateExerciseRound(IEnumerable<VocabularyWord> words)
        {
            var groups = words
                .GroupBy(word => word.Korean, StringComparer.Ordinal)
                .Select(group => (Korean: group.Key, Meanings: group.Select(word => word.Mongolian)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase)))
                .ToArray();
            string[] allMeanings = groups.SelectMany(group => group.Meanings)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            Random.Shared.Shuffle(groups);

            var round = new List<ExerciseQuestion>();
            foreach (var group in groups)
            {
                if (group.Meanings.Count == allMeanings.Length)
                {
                    continue;
                }

                string meaning = group.Meanings.ElementAt(Random.Shared.Next(group.Meanings.Count));
                Random.Shared.Shuffle(allMeanings);
                string[] choices = allMeanings.Where(other => !group.Meanings.Contains(other))
                    .Take(2)
                    .Append(meaning)
                    .ToArray();
                Random.Shared.Shuffle(choices);
                round.Add(new ExerciseQuestion(group.Korean, meaning, choices));
                if (round.Count == 5)
                {
                    break;
                }
            }

            return round;
        }

        private sealed record ExerciseQuestion(string Korean, string Meaning, string[] Choices);
    }
}
