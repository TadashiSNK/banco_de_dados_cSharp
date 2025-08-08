/*
 * Criado por SharpDevelop.
 * Usuário: Alunos
 * Data: 01/08/2025
 * Hora: 19:53
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
namespace Banco_de_Dados
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.nomeText = new System.Windows.Forms.TextBox();
			this.enderecoText = new System.Windows.Forms.TextBox();
			this.telefoneText = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.linhaText = new System.Windows.Forms.TextBox();
			this.button2 = new System.Windows.Forms.Button();
			this.BDAText = new System.Windows.Forms.RichTextBox();
			this.consultaNome = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// nomeText
			// 
			this.nomeText.Location = new System.Drawing.Point(142, 51);
			this.nomeText.Name = "nomeText";
			this.nomeText.Size = new System.Drawing.Size(137, 22);
			this.nomeText.TabIndex = 0;
			// 
			// enderecoText
			// 
			this.enderecoText.Location = new System.Drawing.Point(142, 100);
			this.enderecoText.Name = "enderecoText";
			this.enderecoText.Size = new System.Drawing.Size(137, 22);
			this.enderecoText.TabIndex = 1;
			// 
			// telefoneText
			// 
			this.telefoneText.Location = new System.Drawing.Point(142, 151);
			this.telefoneText.Name = "telefoneText";
			this.telefoneText.Size = new System.Drawing.Size(137, 22);
			this.telefoneText.TabIndex = 2;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(45, 54);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(49, 17);
			this.label1.TabIndex = 3;
			this.label1.Text = "Nome";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(45, 103);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(77, 17);
			this.label2.TabIndex = 4;
			this.label2.Text = "Endereço";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(45, 154);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(72, 17);
			this.label3.TabIndex = 5;
			this.label3.Text = "Telefone";
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(45, 232);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(127, 41);
			this.button1.TabIndex = 6;
			this.button1.Text = "Cadastrar";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// linhaText
			// 
			this.linhaText.Location = new System.Drawing.Point(215, 204);
			this.linhaText.Name = "linhaText";
			this.linhaText.Size = new System.Drawing.Size(64, 22);
			this.linhaText.TabIndex = 7;
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(178, 232);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(101, 41);
			this.button2.TabIndex = 8;
			this.button2.Text = "Consultar";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.Button2Click);
			// 
			// BDAText
			// 
			this.BDAText.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BDAText.Location = new System.Drawing.Point(465, 51);
			this.BDAText.Name = "BDAText";
			this.BDAText.Size = new System.Drawing.Size(466, 405);
			this.BDAText.TabIndex = 9;
			this.BDAText.Text = "";
			// 
			// consultaNome
			// 
			this.consultaNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.consultaNome.Location = new System.Drawing.Point(285, 42);
			this.consultaNome.Name = "consultaNome";
			this.consultaNome.Size = new System.Drawing.Size(46, 40);
			this.consultaNome.TabIndex = 10;
			this.consultaNome.Text = "?";
			this.consultaNome.UseVisualStyleBackColor = true;
			this.consultaNome.Click += new System.EventHandler(this.ConsultaNomeClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1001, 544);
			this.Controls.Add(this.consultaNome);
			this.Controls.Add(this.BDAText);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.linhaText);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.telefoneText);
			this.Controls.Add(this.enderecoText);
			this.Controls.Add(this.nomeText);
			this.Name = "MainForm";
			this.Text = "Banco_de_Dados";
			this.Load += new System.EventHandler(this.MainFormLoad);
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button consultaNome;
		private System.Windows.Forms.RichTextBox BDAText;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.TextBox linhaText;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox telefoneText;
		private System.Windows.Forms.TextBox enderecoText;
		private System.Windows.Forms.TextBox nomeText;
	}
}
