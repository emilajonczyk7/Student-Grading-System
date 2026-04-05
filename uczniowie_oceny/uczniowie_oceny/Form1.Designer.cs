namespace uczniowie_oceny
{
    partial class Form1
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
            this.groupBox_uczen = new System.Windows.Forms.GroupBox();
            this.numericUpDown_historia = new System.Windows.Forms.NumericUpDown();
            this.label_historia = new System.Windows.Forms.Label();
            this.numericUpDown_matematyka = new System.Windows.Forms.NumericUpDown();
            this.label_matematyka = new System.Windows.Forms.Label();
            this.label_polski = new System.Windows.Forms.Label();
            this.numericUpDown_polski = new System.Windows.Forms.NumericUpDown();
            this.textBox_imie = new System.Windows.Forms.TextBox();
            this.label_uczen = new System.Windows.Forms.Label();
            this.button_dodaj = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button_sprawdz = new System.Windows.Forms.Button();
            this.textBox_wynik = new System.Windows.Forms.TextBox();
            this.button_najlepszy_uczeń = new System.Windows.Forms.Button();
            this.textBox_najwyzsza_srednia = new System.Windows.Forms.TextBox();
            this.button_usun_ucznia = new System.Windows.Forms.Button();
            this.button_edytuj_ucznia = new System.Windows.Forms.Button();
            this.groupBox_uczen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_historia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_matematyka)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_polski)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox_uczen
            // 
            this.groupBox_uczen.Controls.Add(this.numericUpDown_historia);
            this.groupBox_uczen.Controls.Add(this.label_historia);
            this.groupBox_uczen.Controls.Add(this.numericUpDown_matematyka);
            this.groupBox_uczen.Controls.Add(this.label_matematyka);
            this.groupBox_uczen.Controls.Add(this.label_polski);
            this.groupBox_uczen.Controls.Add(this.numericUpDown_polski);
            this.groupBox_uczen.Controls.Add(this.textBox_imie);
            this.groupBox_uczen.Controls.Add(this.label_uczen);
            this.groupBox_uczen.Location = new System.Drawing.Point(12, 12);
            this.groupBox_uczen.Name = "groupBox_uczen";
            this.groupBox_uczen.Size = new System.Drawing.Size(200, 313);
            this.groupBox_uczen.TabIndex = 0;
            this.groupBox_uczen.TabStop = false;
            this.groupBox_uczen.Text = "Podaj ucznia";
            // 
            // numericUpDown_historia
            // 
            this.numericUpDown_historia.Location = new System.Drawing.Point(9, 260);
            this.numericUpDown_historia.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numericUpDown_historia.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_historia.Name = "numericUpDown_historia";
            this.numericUpDown_historia.Size = new System.Drawing.Size(120, 22);
            this.numericUpDown_historia.TabIndex = 7;
            this.numericUpDown_historia.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label_historia
            // 
            this.label_historia.AutoSize = true;
            this.label_historia.Location = new System.Drawing.Point(6, 241);
            this.label_historia.Name = "label_historia";
            this.label_historia.Size = new System.Drawing.Size(137, 16);
            this.label_historia.TabIndex = 6;
            this.label_historia.Text = "Podaj ocenę z Historii";
            // 
            // numericUpDown_matematyka
            // 
            this.numericUpDown_matematyka.Location = new System.Drawing.Point(9, 195);
            this.numericUpDown_matematyka.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numericUpDown_matematyka.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_matematyka.Name = "numericUpDown_matematyka";
            this.numericUpDown_matematyka.Size = new System.Drawing.Size(120, 22);
            this.numericUpDown_matematyka.TabIndex = 5;
            this.numericUpDown_matematyka.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label_matematyka
            // 
            this.label_matematyka.AutoSize = true;
            this.label_matematyka.Location = new System.Drawing.Point(6, 176);
            this.label_matematyka.Name = "label_matematyka";
            this.label_matematyka.Size = new System.Drawing.Size(165, 16);
            this.label_matematyka.TabIndex = 4;
            this.label_matematyka.Text = "Podaj ocenę z Matematyki";
            // 
            // label_polski
            // 
            this.label_polski.AutoSize = true;
            this.label_polski.Location = new System.Drawing.Point(6, 107);
            this.label_polski.Name = "label_polski";
            this.label_polski.Size = new System.Drawing.Size(157, 16);
            this.label_polski.TabIndex = 3;
            this.label_polski.Text = "Podaj ocenę z Polskiego";
            // 
            // numericUpDown_polski
            // 
            this.numericUpDown_polski.Location = new System.Drawing.Point(9, 126);
            this.numericUpDown_polski.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numericUpDown_polski.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_polski.Name = "numericUpDown_polski";
            this.numericUpDown_polski.Size = new System.Drawing.Size(120, 22);
            this.numericUpDown_polski.TabIndex = 2;
            this.numericUpDown_polski.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // textBox_imie
            // 
            this.textBox_imie.Location = new System.Drawing.Point(6, 57);
            this.textBox_imie.Name = "textBox_imie";
            this.textBox_imie.Size = new System.Drawing.Size(123, 22);
            this.textBox_imie.TabIndex = 1;
            // 
            // label_uczen
            // 
            this.label_uczen.AutoSize = true;
            this.label_uczen.Location = new System.Drawing.Point(6, 38);
            this.label_uczen.Name = "label_uczen";
            this.label_uczen.Size = new System.Drawing.Size(112, 16);
            this.label_uczen.TabIndex = 0;
            this.label_uczen.Text = "Podaj imię ucznia";
            // 
            // button_dodaj
            // 
            this.button_dodaj.Location = new System.Drawing.Point(12, 342);
            this.button_dodaj.Name = "button_dodaj";
            this.button_dodaj.Size = new System.Drawing.Size(200, 23);
            this.button_dodaj.TabIndex = 1;
            this.button_dodaj.Text = "Dodaj ucznia";
            this.button_dodaj.UseVisualStyleBackColor = true;
            this.button_dodaj.Click += new System.EventHandler(this.button_dodaj_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(253, 13);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(502, 352);
            this.dataGridView1.TabIndex = 2;
            // 
            // button_sprawdz
            // 
            this.button_sprawdz.Location = new System.Drawing.Point(761, 13);
            this.button_sprawdz.Name = "button_sprawdz";
            this.button_sprawdz.Size = new System.Drawing.Size(332, 23);
            this.button_sprawdz.TabIndex = 3;
            this.button_sprawdz.Text = "Sprawdź procent humanistów";
            this.button_sprawdz.UseVisualStyleBackColor = true;
            this.button_sprawdz.Click += new System.EventHandler(this.button_sprawdz_Click);
            // 
            // textBox_wynik
            // 
            this.textBox_wynik.Location = new System.Drawing.Point(761, 47);
            this.textBox_wynik.Multiline = true;
            this.textBox_wynik.Name = "textBox_wynik";
            this.textBox_wynik.Size = new System.Drawing.Size(332, 62);
            this.textBox_wynik.TabIndex = 8;
            // 
            // button_najlepszy_uczeń
            // 
            this.button_najlepszy_uczeń.Location = new System.Drawing.Point(761, 138);
            this.button_najlepszy_uczeń.Name = "button_najlepszy_uczeń";
            this.button_najlepszy_uczeń.Size = new System.Drawing.Size(332, 23);
            this.button_najlepszy_uczeń.TabIndex = 9;
            this.button_najlepszy_uczeń.Text = "Sprawdź ucznia z najwyższą średnią";
            this.button_najlepszy_uczeń.UseVisualStyleBackColor = true;
            this.button_najlepszy_uczeń.Click += new System.EventHandler(this.button_najlepszy_uczeń_Click);
            // 
            // textBox_najwyzsza_srednia
            // 
            this.textBox_najwyzsza_srednia.Location = new System.Drawing.Point(761, 169);
            this.textBox_najwyzsza_srednia.Multiline = true;
            this.textBox_najwyzsza_srednia.Name = "textBox_najwyzsza_srednia";
            this.textBox_najwyzsza_srednia.Size = new System.Drawing.Size(332, 35);
            this.textBox_najwyzsza_srednia.TabIndex = 10;
            // 
            // button_usun_ucznia
            // 
            this.button_usun_ucznia.Location = new System.Drawing.Point(761, 271);
            this.button_usun_ucznia.Name = "button_usun_ucznia";
            this.button_usun_ucznia.Size = new System.Drawing.Size(332, 23);
            this.button_usun_ucznia.TabIndex = 11;
            this.button_usun_ucznia.Text = "Usuń ucznia";
            this.button_usun_ucznia.UseVisualStyleBackColor = true;
            this.button_usun_ucznia.Click += new System.EventHandler(this.button_usun_ucznia_Click);
            // 
            // button_edytuj_ucznia
            // 
            this.button_edytuj_ucznia.Location = new System.Drawing.Point(761, 312);
            this.button_edytuj_ucznia.Name = "button_edytuj_ucznia";
            this.button_edytuj_ucznia.Size = new System.Drawing.Size(332, 23);
            this.button_edytuj_ucznia.TabIndex = 12;
            this.button_edytuj_ucznia.Text = "Edytuj ucznia";
            this.button_edytuj_ucznia.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1112, 382);
            this.Controls.Add(this.button_edytuj_ucznia);
            this.Controls.Add(this.button_usun_ucznia);
            this.Controls.Add(this.textBox_najwyzsza_srednia);
            this.Controls.Add(this.button_najlepszy_uczeń);
            this.Controls.Add(this.textBox_wynik);
            this.Controls.Add(this.button_sprawdz);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button_dodaj);
            this.Controls.Add(this.groupBox_uczen);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox_uczen.ResumeLayout(false);
            this.groupBox_uczen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_historia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_matematyka)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_polski)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_uczen;
        private System.Windows.Forms.NumericUpDown numericUpDown_historia;
        private System.Windows.Forms.Label label_historia;
        private System.Windows.Forms.NumericUpDown numericUpDown_matematyka;
        private System.Windows.Forms.Label label_matematyka;
        private System.Windows.Forms.Label label_polski;
        private System.Windows.Forms.NumericUpDown numericUpDown_polski;
        private System.Windows.Forms.TextBox textBox_imie;
        private System.Windows.Forms.Label label_uczen;
        private System.Windows.Forms.Button button_dodaj;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button_sprawdz;
        private System.Windows.Forms.TextBox textBox_wynik;
        private System.Windows.Forms.Button button_najlepszy_uczeń;
        private System.Windows.Forms.TextBox textBox_najwyzsza_srednia;
        private System.Windows.Forms.Button button_usun_ucznia;
        private System.Windows.Forms.Button button_edytuj_ucznia;
    }
}

