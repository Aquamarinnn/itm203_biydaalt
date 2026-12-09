namespace WinFormsApp1
{
    internal sealed class VocabularyWordDialog : Form
    {
        public VocabularyWord? Word { get; private set; }

        public VocabularyWordDialog(IEnumerable<VocabularyWord> words, VocabularyWord? existing)
        {
            Text = existing is null ? "Үг нэмэх" : "Үг засах";
            Font = new Font("Segoe UI", 10);
            BackColor = AppTheme.Surface;
            ForeColor = AppTheme.Text;
            ClientSize = new Size(460, 390);
            AutoScaleMode = AutoScaleMode.Font;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 1,
                RowCount = 9
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var korean = new TextBox
            {
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Margin = new Padding(3, 4, 3, 12),
                Text = existing?.Korean ?? "",
                AccessibleName = "Солонгос үг",
                Font = new Font("Malgun Gothic", 11)
            };
            var mongolian = new TextBox
            {
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Margin = new Padding(3, 4, 3, 12),
                Text = existing?.Mongolian ?? "",
                AccessibleName = "Монгол утга"
            };
            var pronunciation = new TextBox
            {
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Text,
                Margin = new Padding(3, 4, 3, 12),
                Text = existing?.Pronunciation ?? "",
                PlaceholderText = HangulRomanization.Suggest(korean.Text.Trim()),
                AccessibleName = "Дуудлага"
            };
            korean.TextChanged += (_, _) =>
            {
                pronunciation.PlaceholderText = HangulRomanization.Suggest(korean.Text.Trim());
                if (existing?.Pronunciation is { } original && pronunciation.Text == original
                    && korean.Text.Trim().Normalize() != existing.Korean)
                {
                    pronunciation.Clear();
                }
            };
            var error = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = AppTheme.Danger,
                TextAlign = ContentAlignment.MiddleLeft
            };
            byte[]? customPhoto = existing?.Photo;
            var preview = new PictureBox
            {
                Size = new Size(60, 60),
                BackColor = AppTheme.Background,
                SizeMode = PictureBoxSizeMode.Zoom,
                AccessibleName = "Үгийн зураг"
            };
            preview.Disposed += (_, _) => preview.Image?.Dispose();
            Button choosePhoto = AppTheme.CreateButton("Зураг сонгох");
            Button removePhoto = AppTheme.CreateButton("Өөрийн зургийг арилгах");
            var photoActions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
            photoActions.Controls.AddRange([preview, choosePhoto, removePhoto]);
            korean.TextChanged += (_, _) => RefreshPhoto();
            mongolian.TextChanged += (_, _) => RefreshPhoto();
            choosePhoto.Click += (_, _) =>
            {
                using var picker = new OpenFileDialog
                {
                    Title = "Үгийн зураг сонгох",
                    Filter = "Зургийн файл (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
                };
                if (picker.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    customPhoto = VocabularyPictures.Import(picker.FileName);
                    RefreshPhoto();
                    error.Text = "";
                }
                catch (InvalidDataException exception)
                {
                    error.Text = exception.Message;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException)
                {
                    error.Text = "Зургийг уншиж чадсангүй. Өөр зураг сонгоно уу.";
                }
            };
            removePhoto.Click += (_, _) =>
            {
                customPhoto = null;
                RefreshPhoto();
                error.Text = "";
            };
            RefreshPhoto();

            var actions = new FlowLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };
            Button cancel = AppTheme.CreateButton("Цуцлах");
            cancel.DialogResult = DialogResult.Cancel;
            Button save = AppTheme.CreateButton("Хадгалах", primary: true);
            actions.Controls.AddRange([cancel, save]);

            layout.Controls.Add(new Label { Text = "Солонгос үг", AutoSize = true }, 0, 0);
            layout.Controls.Add(korean, 0, 1);
            layout.Controls.Add(new Label { Text = "Дуудлага (латин үсгээр)", AutoSize = true }, 0, 2);
            layout.Controls.Add(pronunciation, 0, 3);
            layout.Controls.Add(new Label { Text = "Монгол утга", AutoSize = true }, 0, 4);
            layout.Controls.Add(mongolian, 0, 5);
            layout.Controls.Add(photoActions, 0, 6);
            layout.Controls.Add(error, 0, 7);
            layout.Controls.Add(actions, 0, 8);
            Controls.Add(layout);
            AcceptButton = save;
            CancelButton = cancel;

            save.Click += (_, _) =>
            {
                string koreanText = korean.Text.Trim().Normalize();
                string mongolianText = mongolian.Text.Trim().Normalize();

                if (koreanText.Length == 0 || mongolianText.Length == 0)
                {
                    error.Text = "Солонгос үг болон монгол утгыг хоёуланг нь оруулна уу.";
                    (koreanText.Length == 0 ? korean : mongolian).Focus();
                    return;
                }

                string pronunciationText = pronunciation.Text.Trim();
                if (pronunciationText.Length == 0 && pronunciation.PlaceholderText.Length == 0)
                {
                    error.Text = "Дуудлагыг оруулна уу.";
                    pronunciation.Focus();
                    return;
                }

                var candidate = new VocabularyWord(koreanText, mongolianText,
                    pronunciationText.Length == 0 ? null : pronunciationText.Normalize(), customPhoto);
                bool duplicate = words.Any(word => !ReferenceEquals(word, existing)
                    && string.Equals(word.Korean, candidate.Korean, StringComparison.Ordinal)
                    && string.Equals(word.Mongolian, candidate.Mongolian, StringComparison.OrdinalIgnoreCase));
                if (duplicate)
                {
                    error.Text = "Ийм үг, утгатай карт жагсаалтад байна.";
                    return;
                }

                Word = candidate;
                DialogResult = DialogResult.OK;
            };

            void RefreshPhoto()
            {
                Image? previousPhoto = preview.Image;
                preview.Image = VocabularyPictures.CreateImage(new VocabularyWord(
                    korean.Text.Trim().Normalize(), mongolian.Text.Trim().Normalize(), Photo: customPhoto));
                previousPhoto?.Dispose();
                removePhoto.Enabled = customPhoto is not null;
            }
        }
    }
}
