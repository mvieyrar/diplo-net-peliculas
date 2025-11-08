namespace Peliculas.Presentacion.Winforms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonAgregarNuevo = new Button();
            picturePoster = new PictureBox();
            buttonAbrirNavegador = new Button();
            labelSinopsis = new Label();
            labelTitulo = new Label();
            statusStrip1 = new StatusStrip();
            toolStripProgressBar1 = new ToolStripProgressBar();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            listBox1 = new ListBox();
            ((System.ComponentModel.ISupportInitialize)picturePoster).BeginInit();
            SuspendLayout();
            // 
            // buttonAgregarNuevo
            // 
            buttonAgregarNuevo.Location = new Point(12, 67);
            buttonAgregarNuevo.Name = "buttonAgregarNuevo";
            buttonAgregarNuevo.Size = new Size(129, 23);
            buttonAgregarNuevo.TabIndex = 0;
            buttonAgregarNuevo.Text = "Agregar nuevo";
            buttonAgregarNuevo.Click += buttonAgregarNuevo_Click;
            // 
            // picturePoster
            // 
            picturePoster.Location = new Point(684, 146);
            picturePoster.Name = "picturePoster";
            picturePoster.Size = new Size(263, 301);
            picturePoster.SizeMode = PictureBoxSizeMode.StretchImage;
            picturePoster.TabIndex = 1;
            picturePoster.TabStop = false;
            // 
            // buttonAbrirNavegador
            // 
            buttonAbrirNavegador.Location = new Point(687, 492);
            buttonAbrirNavegador.Name = "buttonAbrirNavegador";
            buttonAbrirNavegador.Size = new Size(75, 23);
            buttonAbrirNavegador.TabIndex = 2;
            buttonAbrirNavegador.Text = "Ver trailer";
            buttonAbrirNavegador.UseVisualStyleBackColor = true;
            buttonAbrirNavegador.Click += buttonAbrirNavegador_Click;
            // 
            // labelSinopsis
            // 
            labelSinopsis.AutoSize = true;
            labelSinopsis.Location = new Point(366, 146);
            labelSinopsis.Name = "labelSinopsis";
            labelSinopsis.Size = new Size(38, 15);
            labelSinopsis.TabIndex = 4;
            labelSinopsis.Text = "label1";
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(370, 94);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(38, 15);
            labelTitulo.TabIndex = 5;
            labelTitulo.Text = "label1";
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 620);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(973, 22);
            statusStrip1.TabIndex = 0;
            // 
            // toolStripProgressBar1
            // 
            toolStripProgressBar1.Name = "toolStripProgressBar1";
            toolStripProgressBar1.Size = new Size(100, 16);
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(118, 17);
            toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBox1.DisplayMember = "Titulo";
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(24, 107);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(302, 484);
            listBox1.TabIndex = 6;
            listBox1.ValueMember = "Titulo";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(973, 642);
            Controls.Add(listBox1);
            Controls.Add(statusStrip1);
            Controls.Add(labelTitulo);
            Controls.Add(labelSinopsis);
            Controls.Add(buttonAbrirNavegador);
            Controls.Add(picturePoster);
            Controls.Add(buttonAgregarNuevo);
            Name = "Form1";
            Text = "Peliculas";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picturePoster).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonAgregarNuevo;
        private PictureBox picturePoster;
        private Button buttonAbrirNavegador;
        private Label labelSinopsis;
        private Label labelTitulo;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripProgressBar toolStripProgressBar1;
        private ListBox listBox1;
    }
}
