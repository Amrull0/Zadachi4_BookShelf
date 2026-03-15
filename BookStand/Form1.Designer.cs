namespace BookStand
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

        private void InitializeComponent()
        {
            this.groupBoxBooks = new System.Windows.Forms.GroupBox();
            this.lblBook1Info = new System.Windows.Forms.Label();
            this.lblBook2Info = new System.Windows.Forms.Label();

            this.groupBoxVisitors = new System.Windows.Forms.GroupBox();
            this.lblVisitor1Info = new System.Windows.Forms.Label();
            this.lblVisitor2Info = new System.Windows.Forms.Label();
            this.lblVisitor3Info = new System.Windows.Forms.Label();
            this.lblTotalVisitors = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // groupBoxBooks
            this.groupBoxBooks.Location = new System.Drawing.Point(12, 12);
            this.groupBoxBooks.Name = "groupBoxBooks";
            this.groupBoxBooks.Size = new System.Drawing.Size(460, 80);
            this.groupBoxBooks.TabIndex = 0;
            this.groupBoxBooks.TabStop = false;
            this.groupBoxBooks.Text = "Книги";

            // lblBook1Info
            this.lblBook1Info.AutoSize = true;
            this.lblBook1Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblBook1Info.Location = new System.Drawing.Point(15, 25);
            this.lblBook1Info.Name = "lblBook1Info";
            this.lblBook1Info.Size = new System.Drawing.Size(410, 15);
            this.lblBook1Info.TabIndex = 0;
            this.lblBook1Info.Text = "Книга 1: «Война и мир», Лев Толстой (1869)";

            // lblBook2Info
            this.lblBook2Info.AutoSize = true;
            this.lblBook2Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblBook2Info.Location = new System.Drawing.Point(15, 50);
            this.lblBook2Info.Name = "lblBook2Info";
            this.lblBook2Info.Size = new System.Drawing.Size(360, 15);
            this.lblBook2Info.TabIndex = 1;
            this.lblBook2Info.Text = "Книга 2: «Неизвестно», Неизвестен (0)";

            // groupBoxVisitors
            this.groupBoxVisitors.Location = new System.Drawing.Point(12, 100);
            this.groupBoxVisitors.Name = "groupBoxVisitors";
            this.groupBoxVisitors.Size = new System.Drawing.Size(460, 130);
            this.groupBoxVisitors.TabIndex = 1;
            this.groupBoxVisitors.TabStop = false;
            this.groupBoxVisitors.Text = "Посетители";

            // lblVisitor1Info
            this.lblVisitor1Info.AutoSize = true;
            this.lblVisitor1Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblVisitor1Info.Location = new System.Drawing.Point(15, 25);
            this.lblVisitor1Info.Name = "lblVisitor1Info";
            this.lblVisitor1Info.Size = new System.Drawing.Size(140, 15);
            this.lblVisitor1Info.TabIndex = 0;
            this.lblVisitor1Info.Text = "Посетитель 1: Анна";

            // lblVisitor2Info
            this.lblVisitor2Info.AutoSize = true;
            this.lblVisitor2Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblVisitor2Info.Location = new System.Drawing.Point(15, 50);
            this.lblVisitor2Info.Name = "lblVisitor2Info";
            this.lblVisitor2Info.Size = new System.Drawing.Size(146, 15);


            this.lblVisitor2Info.TabIndex = 1;
            this.lblVisitor2Info.Text = "Посетитель 2: Борис";

            // lblVisitor3Info
            this.lblVisitor3Info.AutoSize = true;
            this.lblVisitor3Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblVisitor3Info.Location = new System.Drawing.Point(15, 75);
            this.lblVisitor3Info.Name = "lblVisitor3Info";
            this.lblVisitor3Info.Size = new System.Drawing.Size(148, 15);
            this.lblVisitor3Info.TabIndex = 2;
            this.lblVisitor3Info.Text = "Посетитель 3: Виктор";

            // lblTotalVisitors
            this.lblTotalVisitors.AutoSize = true;
            this.lblTotalVisitors.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalVisitors.Location = new System.Drawing.Point(15, 100);
            this.lblTotalVisitors.Name = "lblTotalVisitors";
            this.lblTotalVisitors.Size = new System.Drawing.Size(230, 17);
            this.lblTotalVisitors.TabIndex = 3;
            this.lblTotalVisitors.Text = "Всего создано посетителей: 3";

            // Добавляем элементы в группы
            this.groupBoxBooks.Controls.Add(this.lblBook1Info);
            this.groupBoxBooks.Controls.Add(this.lblBook2Info);

            this.groupBoxVisitors.Controls.Add(this.lblVisitor1Info);
            this.groupBoxVisitors.Controls.Add(this.lblVisitor2Info);
            this.groupBoxVisitors.Controls.Add(this.lblVisitor3Info);
            this.groupBoxVisitors.Controls.Add(this.lblTotalVisitors);

            // Добавляем группы на форму
            this.Controls.Add(this.groupBoxBooks);
            this.Controls.Add(this.groupBoxVisitors);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 241);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Демонстрация классов Book и Visitor";
            this.ResumeLayout(false);
        }

        #region Элементы управления
        private System.Windows.Forms.GroupBox groupBoxBooks;
        private System.Windows.Forms.Label lblBook1Info;
        private System.Windows.Forms.Label lblBook2Info;

        private System.Windows.Forms.GroupBox groupBoxVisitors;
        private System.Windows.Forms.Label lblVisitor1Info;
        private System.Windows.Forms.Label lblVisitor2Info;
        private System.Windows.Forms.Label lblVisitor3Info;
        private System.Windows.Forms.Label lblTotalVisitors;
        #endregion
    }
}