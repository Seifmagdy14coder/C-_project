namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            BookID = new Label();
            BookName = new Label();
            txtBookName = new TextBox();
            txtBookID = new TextBox();
            txtAuthor = new TextBox();
            txtPrice = new TextBox();
            Author = new Label();
            Price = new Label();
            Create = new Button();
            Insert = new Button();
            SearchButton = new Button();
            Modify = new Button();
            Delete = new Button();
            grpBookInfo = new GroupBox();
            grpActions = new GroupBox();
            dgvBooks = new DataGridView();

            grpBookInfo.SuspendLayout();
            grpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();

            // BookID
            BookID.AutoSize = true;
            BookID.Location = new Point(15, 26);
            BookID.Name = "BookID";
            BookID.Size = new Size(65, 20);
            BookID.TabIndex = 3;
            BookID.Text = "Book ID:";

            // BookName
            BookName.AutoSize = true;
            BookName.Location = new Point(15, 85);
            BookName.Name = "BookName";
            BookName.Size = new Size(90, 20);
            BookName.TabIndex = 4;
            BookName.Text = "Book Name:";

            // txtBookName
            txtBookName.Location = new Point(29, 108);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(339, 27);
            txtBookName.TabIndex = 5;

            // txtBookID
            txtBookID.Location = new Point(29, 49);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(339, 27);
            txtBookID.TabIndex = 6;

            // txtAuthor
            txtAuthor.Location = new Point(29, 173);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(339, 27);
            txtAuthor.TabIndex = 7;

            //txtPrice 
            txtPrice.Location = new Point(29, 226);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(339, 27);
            txtPrice.TabIndex = 8;

            // Author
            Author.AutoSize = true;
            Author.Location = new Point(15, 150);
            Author.Name = "Author";
            Author.Size = new Size(57, 20);
            Author.TabIndex = 9;
            Author.Text = "Author:";

            // Price 
            Price.AutoSize = true;
            Price.Location = new Point(15, 203);
            Price.Name = "Price";
            Price.Size = new Size(44, 20);
            Price.TabIndex = 10;
            Price.Text = "Price:";

            // Create
            Create.BackColor = Color.SteelBlue;
            Create.Cursor = Cursors.Hand;
            Create.FlatAppearance.BorderSize = 0;
            Create.FlatStyle = FlatStyle.Flat;
            Create.ForeColor = Color.White;
            Create.Location = new Point(30, 213);
            Create.Name = "Create";
            Create.Size = new Size(328, 50);
            Create.TabIndex = 11;
            Create.Text = "Create File";
            Create.UseVisualStyleBackColor = false;
            Create.Click += Create_Click;

            // Insert
            Insert.BackColor = Color.SteelBlue;
            Insert.Cursor = Cursors.Hand;
            Insert.FlatAppearance.BorderSize = 0;
            Insert.FlatStyle = FlatStyle.Flat;
            Insert.ForeColor = Color.White;
            Insert.Location = new Point(30, 49);
            Insert.Name = "Insert";
            Insert.Size = new Size(154, 50);
            Insert.TabIndex = 12;
            Insert.Text = "Insert";
            Insert.UseVisualStyleBackColor = false;
            Insert.Click += Insert_Click;

            // SearchButton
            SearchButton.BackColor = Color.SteelBlue;
            SearchButton.Cursor = Cursors.Hand;
            SearchButton.FlatAppearance.BorderSize = 0;
            SearchButton.FlatStyle = FlatStyle.Flat;
            SearchButton.ForeColor = Color.White;
            SearchButton.Location = new Point(195, 135);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(163, 50);
            SearchButton.TabIndex = 13;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = false;
            SearchButton.Click += Search;

            // Modify
            Modify.BackColor = Color.SteelBlue;
            Modify.Cursor = Cursors.Hand;
            Modify.FlatAppearance.BorderSize = 0;
            Modify.FlatStyle = FlatStyle.Flat;
            Modify.ForeColor = Color.White;
            Modify.Location = new Point(195, 49);
            Modify.Name = "Modify";
            Modify.Size = new Size(163, 50);
            Modify.TabIndex = 14;
            Modify.Text = "Modify";
            Modify.UseVisualStyleBackColor = false;
            Modify.Click += Modify_Click;

            // Delete
            Delete.BackColor = Color.SteelBlue;
            Delete.Cursor = Cursors.Hand;
            Delete.FlatAppearance.BorderSize = 0;
            Delete.FlatStyle = FlatStyle.Flat;
            Delete.ForeColor = Color.White;
            Delete.Location = new Point(30, 135);
            Delete.Name = "Delete";
            Delete.Size = new Size(154, 50);
            Delete.TabIndex = 15;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;

            // grpBookInfo
            grpBookInfo.Controls.Add(BookID);
            grpBookInfo.Controls.Add(txtBookID);
            grpBookInfo.Controls.Add(BookName);
            grpBookInfo.Controls.Add(txtBookName);
            grpBookInfo.Controls.Add(Author);
            grpBookInfo.Controls.Add(txtAuthor);
            grpBookInfo.Controls.Add(Price);
            grpBookInfo.Controls.Add(txtPrice);
            grpBookInfo.ForeColor = Color.AliceBlue;
            grpBookInfo.Location = new Point(34, 31);
            grpBookInfo.Name = "grpBookInfo";
            grpBookInfo.Size = new Size(393, 289);
            grpBookInfo.TabIndex = 17;
            grpBookInfo.TabStop = false;
            grpBookInfo.Text = "Book Information";

            // grpActions
            grpActions.Controls.Add(Insert);
            grpActions.Controls.Add(Delete);
            grpActions.Controls.Add(Modify);
            grpActions.Controls.Add(SearchButton);
            grpActions.Controls.Add(Create);
            grpActions.ForeColor = Color.AliceBlue;
            grpActions.Location = new Point(465, 31);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(386, 289);
            grpActions.TabIndex = 18;
            grpActions.TabStop = false;
            grpActions.Text = "Book Actions";

            // dgvBooks
            dgvBooks.BackgroundColor = Color.FromArgb(23, 32, 51);
            dgvBooks.BorderStyle = BorderStyle.None;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.GridColor = Color.FromArgb(52, 68, 92);
            dgvBooks.Location = new Point(34, 349);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.Size = new Size(817, 300);
            dgvBooks.TabIndex = 19;
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.MultiSelect = false;
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.DefaultCellStyle.BackColor = Color.FromArgb(32, 45, 67);
            dgvBooks.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvBooks.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(38, 58, 89);
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(41, 57, 80);
            dgvBooks.CellClick += dgvBooks_CellClick;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 55, 72);
            ClientSize = new Size(882, 703);
            Controls.Add(dgvBooks);
            Controls.Add(grpActions);
            Controls.Add(grpBookInfo);
            ForeColor = Color.DarkBlue;
            MinimumSize = new Size(900, 750);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            Load += Form1_Load;
            grpBookInfo.ResumeLayout(false);
            grpBookInfo.PerformLayout();
            grpActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label BookID;
        private Label BookName;
        private TextBox txtBookName;
        private TextBox txtBookID;
        private TextBox txtAuthor;
        private TextBox txtPrice;
        private Label Author;
        private Label Price;
        private Button Create;
        private Button Insert;
        private Button SearchButton;
        private Button Modify;
        private Button Delete;
        private GroupBox grpBookInfo;
        private GroupBox grpActions;
        private DataGridView dgvBooks;
    }
}