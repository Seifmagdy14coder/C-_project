namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly BookFileManager fileManager = new BookFileManager();
        public Form1()
        {
            InitializeComponent();
        }
        // Create File
        private void Create_Click(object sender, EventArgs e)
        {
            fileManager.CreateFile();
            MessageBox.Show("File Created Successfully!");
        }
        // Insert Book
        private void Insert_Click(object sender, EventArgs e)
        {      
            if (!int.TryParse(txtBookID.Text, out int bookID))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBookName.Text))
            {
                MessageBox.Show("Please enter Book Name.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Please enter Author.");
                return;
            }
            if (!double.TryParse(txtPrice.Text, out double price) || price < 0)
            {
                MessageBox.Show("Please enter a valid Price.");
                return;
            }
            Book book = new Book
            {
                BookID = bookID,
                BookName = txtBookName.Text,
                Author = txtAuthor.Text,
                Price = price
            };
            bool inserted = fileManager.InsertBook(book);
            if (inserted)
            {
                LoadBooks();
                MessageBox.Show("Book inserted successfully!");
            }
            else
            {
                MessageBox.Show("This Book ID already exists.");
            }
        }
        // Search Book by Name
        private void Search(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookName.Text))
            {
                MessageBox.Show("Please enter Book Name.");
                return;
            }
            dgvBooks.DataSource = null;
            List<Book> books = fileManager.SearchBook(txtBookName.Text.Trim());
            if (books.Count > 0)
            {
                dgvBooks.DataSource = books;
                MessageBox.Show(books.Count + " book(s) found.");
            }
            else
            {
                MessageBox.Show("Book not found.");
            }
        }
        // Modify Book
        private void Modify_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int bookID))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBookName.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Book Name and Author are required.");
                return;
            }
            if (!double.TryParse(txtPrice.Text, out double price) || price < 0)
            {
                MessageBox.Show("Please enter a valid Price.");
                return;
            }
            Book updatedBook = new Book
            {
                BookID = bookID,
                BookName = txtBookName.Text,
                Author = txtAuthor.Text,
                Price = price
            };
            bool modified = fileManager.ModifyBook(bookID, updatedBook);
            if (modified)
            {
                MessageBox.Show("Book modified successfully.");
                LoadBooks();
            }
            else
            {
                MessageBox.Show("Book not found.");
            }
        }
        // Delete Book
        private void Delete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int bookID))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this book?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result != DialogResult.Yes)
            {
                return;
            }
            bool deleted = fileManager.DeleteBook(bookID);
            if (deleted)
            {
                MessageBox.Show("Book deleted successfully.");
                txtBookID.Clear();
                txtBookName.Clear();
                txtAuthor.Clear();
                txtPrice.Clear();
                LoadBooks();
            }
            else
            {
                MessageBox.Show("Book not found.");
            }
        }
        // Load Form
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }
        // Select Book from DataGridView
        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            if (dgvBooks.Rows[e.RowIndex].DataBoundItem is not Book selectedBook)
            {
                return;
            }
            txtBookID.Text = selectedBook.BookID.ToString();
            txtBookName.Text = selectedBook.BookName;
            txtAuthor.Text = selectedBook.Author;
            txtPrice.Text = selectedBook.Price.ToString();
        }
        // Display All Books
        private void LoadBooks()
        {
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = fileManager.GetAllBooks();
        }
    }
}