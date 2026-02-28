namespace lab5
{
    partial class Lab5Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAuthorName = new TextBox();
            textBookTitle = new TextBox();
            btnAddBook = new Button();
            listBoxBooks = new ListBox();
            btnShowBooks = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtBookID = new TextBox();
            btnUpdateBox = new Button();
            btnDeleteBook = new Button();
            txtSearchBox = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(552, 122);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(186, 23);
            txtAuthorName.TabIndex = 0;
            // 
            // textBookTitle
            // 
            textBookTitle.Location = new Point(552, 196);
            textBookTitle.Name = "textBookTitle";
            textBookTitle.Size = new Size(186, 23);
            textBookTitle.TabIndex = 1;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(552, 320);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(87, 35);
            btnAddBook.TabIndex = 2;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(43, 96);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(433, 304);
            listBoxBooks.TabIndex = 3;
            // 
            // btnShowBooks
            // 
            btnShowBooks.Location = new Point(651, 320);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(87, 35);
            btnShowBooks.TabIndex = 4;
            btnShowBooks.Text = "Show";
            btnShowBooks.UseVisualStyleBackColor = true;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(552, 96);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 5;
            label1.Text = "Author:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(552, 169);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 6;
            label2.Text = "Book:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(552, 249);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 8;
            label3.Text = "BookId:";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(552, 276);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(186, 23);
            txtBookID.TabIndex = 7;
            // 
            // btnUpdateBox
            // 
            btnUpdateBox.Location = new Point(552, 361);
            btnUpdateBox.Name = "btnUpdateBox";
            btnUpdateBox.Size = new Size(87, 35);
            btnUpdateBox.TabIndex = 9;
            btnUpdateBox.Text = "Update";
            btnUpdateBox.UseVisualStyleBackColor = true;
            btnUpdateBox.Click += btnUpdateBox_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(651, 361);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(87, 35);
            btnDeleteBook.TabIndex = 10;
            btnDeleteBook.Text = "Delete";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // txtSearchBox
            // 
            txtSearchBox.Location = new Point(43, 50);
            txtSearchBox.Name = "txtSearchBox";
            txtSearchBox.Size = new Size(186, 23);
            txtSearchBox.TabIndex = 11;
            txtSearchBox.TextChanged += txtSearchBox_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 30);
            label4.Name = "label4";
            label4.Size = new Size(101, 15);
            label4.TabIndex = 12;
            label4.Text = "Search by Author:";
            // 
            // Lab5Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(txtSearchBox);
            Controls.Add(btnDeleteBook);
            Controls.Add(btnUpdateBox);
            Controls.Add(label3);
            Controls.Add(txtBookID);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnShowBooks);
            Controls.Add(listBoxBooks);
            Controls.Add(btnAddBook);
            Controls.Add(textBookTitle);
            Controls.Add(txtAuthorName);
            Name = "Lab5Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab5Form";
            Load += Lab5Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAuthorName;
        private TextBox textBookTitle;
        private Button btnAddBook;
        private ListBox listBoxBooks;
        private Button btnShowBooks;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtBookID;
        private Button btnUpdateBox;
        private Button btnDeleteBook;
        private TextBox txtSearchBox;
        private Label label4;
    }
}