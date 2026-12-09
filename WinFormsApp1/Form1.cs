using System.ComponentModel;
using System.Text.Json;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private static readonly VocabularyWord[] SampleWords =
        [
            new("학교", "сургууль"),
            new("책", "ном"),
            new("물", "ус"),
            new("사과", "алим"),
            new("친구", "найз")
        ];

        private readonly VocabularyStore vocabularyStore;
        private readonly BindingList<VocabularyWord> words;
        private readonly bool canEditWords;

        public Form1() : this(new VocabularyStore(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "KoreanVocabulary", "words.json")))
        {
        }

        internal Form1(VocabularyStore vocabularyStore)
        {
            InitializeComponent();
            this.vocabularyStore = vocabularyStore;
            try
            {
                List<VocabularyWord>? savedWords = LicenseManager.UsageMode == LicenseUsageMode.Designtime
                    ? null
                    : vocabularyStore.Load();
                words = new BindingList<VocabularyWord>(savedWords ?? [.. SampleWords]);
                canEditWords = true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
            {
                words = [];
                Shown += (_, _) => MessageBox.Show(this,
                    $"Үгийн жагсаалтыг уншиж чадсангүй. Файлыг шалгаад аппыг дахин нээнэ үү.\n\n{vocabularyStore.FilePath}\n\n{error.Message}",
                    "Унших алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Text = "Солонгос үг цээжлэх";
            Font = new Font("Segoe UI", 10);
            BackColor = AppTheme.Background;
            ForeColor = AppTheme.Text;
            ClientSize = new Size(900, 620);
            MinimumSize = new Size(460, 550);
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(20, 8, 20, 20);

            var heading = new Label
            {
                Text = Text,
                Dock = DockStyle.Top,
                Height = 56,
                Padding = new Padding(4, 0, 0, 0),
                Font = new Font("Segoe UI Semibold", 23),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(18, 9),
                DrawMode = TabDrawMode.OwnerDrawFixed
            };
            tabs.DrawItem += DrawTab;
            TabPage reviewTab = CreateReviewTab(out Button reviewAction);
            tabs.TabPages.Add(reviewTab);
            tabs.TabPages.Add(CreateExerciseTab());
            tabs.TabPages.Add(CreateVocabularyTab());
            tabs.SelectedIndexChanged += (_, _) =>
                AcceptButton = tabs.SelectedTab == reviewTab ? reviewAction : null;
            Controls.Add(tabs);
            Controls.Add(heading);
            AcceptButton = reviewAction;
        }

        private static void DrawTab(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tabs || e.Index < 0)
            {
                return;
            }

            bool selected = e.Index == tabs.SelectedIndex;
            using var background = new SolidBrush(selected ? AppTheme.Tint : AppTheme.Background);
            using var accent = new SolidBrush(AppTheme.Accent);
            e.Graphics.FillRectangle(background, e.Bounds);
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, e.Bounds,
                selected && !SystemInformation.HighContrast ? AppTheme.Accent : AppTheme.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (selected)
            {
                e.Graphics.FillRectangle(accent, e.Bounds.Left, e.Bounds.Bottom - 3, e.Bounds.Width, 3);
            }
            if (selected && tabs.Focused && (e.State & DrawItemState.Focus) != 0)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(e.Bounds, -4, -4));
            }
        }

        private TabPage CreateReviewTab(out Button reviewAction)
        {
            var tab = new TabPage("Үг давтах")
            {
                BackColor = AppTheme.Background,
                Padding = new Padding(14)
            };
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 8
            };
            card.Paint += (_, e) =>
            {
                using var border = new Pen(AppTheme.Border);
                e.Graphics.DrawRectangle(border, 0, 0, card.ClientSize.Width - 1, card.ClientSize.Height - 1);
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var cardCount = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.None,
                BackColor = AppTheme.Tint,
                ForeColor = AppTheme.Text,
                Font = new Font("Segoe UI Semibold", 10),
                Padding = new Padding(12, 4, 12, 4)
            };

            var koreanWord = new Label
            {
                Font = new Font("Malgun Gothic", 38, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomCenter,
                AutoEllipsis = true
            };
            var pronunciationLabel = new Label
            {
                Font = new Font("Segoe UI", 15),
                ForeColor = AppTheme.Muted,
                Dock = DockStyle.Fill,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };

            var meaning = new Label
            {
                Font = new Font("Segoe UI Semibold", 19),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                Visible = false
            };
            var picture = new PictureBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 6, 2, 6),
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
            };
            card.Disposed += (_, _) => picture.Image?.Dispose();

            Button toggleMeaning = AppTheme.CreateButton("");
            toggleMeaning.Anchor = AnchorStyles.None;
            Button previous = AppTheme.CreateButton("Өмнөх");
            Button next = AppTheme.CreateButton("Дараах");
            Button known = AppTheme.CreateButton("Мэдсэн", primary: true);
            Button missed = AppTheme.CreateButton("Дахин давтах");
            Button retry = AppTheme.CreateButton("Мартсан үгсээ давтах", primary: true);
            Button restart = AppTheme.CreateButton("Бүх үгээ давтах");
            FlowLayoutPanel navigation = CreateButtonRow(previous, next);
            FlowLayoutPanel answers = CreateButtonRow(missed, known);
            FlowLayoutPanel results = CreateButtonRow(retry, restart);

            card.Controls.Add(cardCount, 0, 0);
            card.Controls.Add(koreanWord, 0, 1);
            card.Controls.Add(pronunciationLabel, 0, 2);
            card.Controls.Add(meaning, 0, 3);
            card.Controls.Add(toggleMeaning, 0, 4);
            card.Controls.Add(answers, 0, 5);
            card.Controls.Add(navigation, 0, 6);
            card.Controls.Add(results, 0, 7);
            card.Controls.Add(picture, 1, 1);
            card.SetRowSpan(picture, 3);
            foreach (Control control in new Control[] { cardCount, toggleMeaning, answers, navigation, results })
            {
                card.SetColumnSpan(control, 2);
            }
            tab.Controls.Add(card);
            reviewAction = toggleMeaning;

            var session = new ReviewSession(words);
            VocabularyWord? picturedWord = null;
            previous.Click += (_, _) => MoveCard(-1);
            next.Click += (_, _) => MoveCard(1);
            toggleMeaning.Click += (_, _) => SetMeaningVisibility(!meaning.Visible);
            known.Click += (_, _) => MarkCard(true);
            missed.Click += (_, _) => MarkCard(false);
            retry.Click += (_, _) =>
            {
                session.RetryMissed();
                ShowCard();
            };
            restart.Click += (_, _) =>
            {
                session.Restart();
                ShowCard();
            };
            words.ListChanged += (_, change) =>
            {
                session.UpdateDeck(words, change);
                ShowCard();
            };
            ShowCard();
            return tab;

            void MoveCard(int offset)
            {
                session.Move(offset);
                ShowCard();
            }

            void MarkCard(bool remembered)
            {
                session.Mark(remembered);
                ShowCard();
            }

            void ShowCard()
            {
                bool finished = session.IsFinished;
                bool hasWords = session.Count > 0;
                toggleMeaning.Visible = !finished;
                navigation.Visible = !finished;
                answers.Visible = hasWords && !finished;
                results.Visible = finished;
                pronunciationLabel.Visible = hasWords && !finished;
                toggleMeaning.Enabled = hasWords && !finished;
                previous.Enabled = !finished && session.Position > 1;
                next.Enabled = !finished && session.Position < session.Count;
                retry.Visible = finished && session.KnownCount < session.Count;
                SetMeaningVisibility(false);
                VocabularyWord? word = finished ? null : session.CurrentWord;
                if (!ReferenceEquals(picturedWord, word))
                {
                    picturedWord = word;
                    Image? previousPhoto = picture.Image;
                    picture.Image = VocabularyPictures.CreateImage(word);
                    previousPhoto?.Dispose();
                    bool hasPicture = picture.Image is not null;
                    picture.Visible = hasPicture;
                    picture.AccessibleName = word?.Korean;
                    card.ColumnStyles[0].Width = hasPicture ? 60 : 100;
                    card.ColumnStyles[1].Width = hasPicture ? 40 : 0;
                }

                if (finished)
                {
                    cardCount.Text = "Ээлж дууслаа";
                    koreanWord.Text = $"{session.KnownCount} / {session.Count}";
                    meaning.Text = "Мэдсэн үг";
                    meaning.Visible = true;
                    return;
                }

                koreanWord.Text = word?.Korean ?? "";
                pronunciationLabel.Text = word?.DisplayPronunciation is { Length: > 0 } pronunciation
                    ? $"({pronunciation})"
                    : "";
                meaning.Text = word?.Mongolian ?? "";
                cardCount.Text = hasWords ? $"{session.Position} / {session.Count}" : "Үгийн жагсаалт хоосон байна";
                if (session.CurrentAnswer is bool remembered)
                {
                    cardCount.Text += remembered ? " · Мэдсэн" : " · Дахин давтах";
                }
            }

            void SetMeaningVisibility(bool visible)
            {
                meaning.Visible = visible;
                toggleMeaning.Text = visible ? "Утгыг нуух" : "Утгыг харуулах";
            }
        }

        private static FlowLayoutPanel CreateButtonRow(params Button[] buttons)
        {
            var row = new FlowLayoutPanel
            {
                AutoSize = true,
                Anchor = AnchorStyles.None,
                WrapContents = false
            };
            row.Controls.AddRange(buttons);
            return row;
        }

        private TabPage CreateVocabularyTab()
        {
            var tab = new TabPage("Үгийн жагсаалт") { BackColor = AppTheme.Background };
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 1,
                RowCount = 2
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = AppTheme.Surface,
                BorderStyle = BorderStyle.None,
                GridColor = AppTheme.Border,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                EnableHeadersVisualStyles = false
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Tint;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Text;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AppTheme.Tint;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = AppTheme.Text;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.DefaultCellStyle.BackColor = AppTheme.Surface;
            grid.DefaultCellStyle.ForeColor = AppTheme.Text;
            grid.DefaultCellStyle.SelectionBackColor = SystemInformation.HighContrast ? AppTheme.Accent : AppTheme.Tint;
            grid.DefaultCellStyle.SelectionForeColor = SystemInformation.HighContrast ? AppTheme.AccentText : AppTheme.Text;
            grid.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            grid.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.Background;
            var pictures = new Dictionary<VocabularyWord, Bitmap>(ReferenceEqualityComparer.Instance);
            var blankPicture = new Bitmap(1, 1);
            grid.RowTemplate.Height = 62;
            grid.Columns.Add(new DataGridViewImageColumn
            {
                HeaderText = "Зураг",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 68,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            grid.CellFormatting += (_, e) =>
            {
                if (e.ColumnIndex == 0 && e.RowIndex >= 0 && grid.Rows[e.RowIndex].DataBoundItem is VocabularyWord word)
                {
                    if (!pictures.TryGetValue(word, out Bitmap? photo))
                    {
                        using Bitmap? original = VocabularyPictures.CreateImage(word);
                        if (original is null)
                        {
                            photo = blankPicture;
                        }
                        else
                        {
                            double scale = 48d / Math.Max(original.Width, original.Height);
                            photo = new Bitmap(original, Math.Max(1, (int)(original.Width * scale)),
                                Math.Max(1, (int)(original.Height * scale)));
                        }
                        pictures.Add(word, photo);
                    }

                    e.Value = photo;
                    e.FormattingApplied = true;
                }
            };
            words.ListChanged += (_, _) =>
            {
                var currentWords = words.ToHashSet(ReferenceEqualityComparer.Instance);
                foreach (VocabularyWord removed in pictures.Keys.Where(word => !currentWords.Contains(word)).ToArray())
                {
                    if (pictures.Remove(removed, out Bitmap? photo) && photo != blankPicture)
                    {
                        photo.Dispose();
                    }
                }
            };
            grid.Disposed += (_, _) =>
            {
                foreach (Bitmap photo in pictures.Values)
                {
                    if (photo != blankPicture)
                    {
                        photo.Dispose();
                    }
                }

                blankPicture.Dispose();
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(VocabularyWord.Korean),
                HeaderText = "Солонгос үг",
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Malgun Gothic", 11) }
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(VocabularyWord.DisplayPronunciation),
                HeaderText = "Дуудлага",
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(VocabularyWord.Mongolian),
                HeaderText = "Монгол утга",
                FillWeight = 125,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
            Button add = AppTheme.CreateButton("Нэмэх", primary: true);
            add.Enabled = canEditWords;
            Button edit = AppTheme.CreateButton("Засах");
            edit.Enabled = false;
            Button delete = AppTheme.CreateButton("Устгах", danger: true);
            delete.Enabled = false;
            actions.Controls.AddRange([add, edit, delete]);

            layout.Controls.Add(grid, 0, 0);
            layout.Controls.Add(actions, 0, 1);
            tab.Controls.Add(layout);

            add.Click += (_, _) => EditWord(null);
            edit.Click += (_, _) =>
            {
                if (grid.CurrentRow?.DataBoundItem is VocabularyWord word)
                {
                    EditWord(word);
                }
            };
            delete.Click += (_, _) =>
            {
                if (grid.CurrentRow?.DataBoundItem is VocabularyWord word
                    && MessageBox.Show(this, $"«{word.Korean}» үгийг устгах уу?", "Үг устгах",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    var updatedWords = words.ToList();
                    updatedWords.Remove(word);
                    if (TrySaveWords(updatedWords))
                    {
                        words.Remove(word);
                    }
                }
            };
            grid.CurrentCellChanged += (_, _) =>
                edit.Enabled = delete.Enabled = canEditWords && grid.CurrentRow?.DataBoundItem is VocabularyWord;
            grid.DataSource = words;
            return tab;
        }

        private void EditWord(VocabularyWord? existing)
        {
            using var editor = new VocabularyWordDialog(words, existing);
            if (editor.ShowDialog(this) != DialogResult.OK || editor.Word is not { } word)
            {
                return;
            }

            var updatedWords = words.ToList();
            int index = existing is null ? -1 : words.IndexOf(existing);
            if (index < 0)
            {
                updatedWords.Add(word);
            }
            else
            {
                updatedWords[index] = word;
            }

            if (!TrySaveWords(updatedWords))
            {
                return;
            }

            if (index < 0)
            {
                words.Add(word);
            }
            else
            {
                words[index] = word;
            }
        }

        private bool TrySaveWords(IReadOnlyList<VocabularyWord> updatedWords)
        {
            try
            {
                vocabularyStore.Save(updatedWords);
                return true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this,
                    $"Өөрчлөлтийг хадгалж чадсангүй.\n\n{vocabularyStore.FilePath}\n\n{error.Message}",
                    "Хадгалах алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
