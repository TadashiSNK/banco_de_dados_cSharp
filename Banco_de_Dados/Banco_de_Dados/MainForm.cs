/*
 * Criado por SharpDevelop.
 * Usuário: Alunos
 * Data: 01/08/2025
 * Hora: 19:53
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Banco_de_Dados
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() cal
			InitializeComponent();
			
			//
			// TODO: Add constl is required for Windows Forms designer support.
			//ructor code after the InitializeComponent() call.
			//
		}

		
		
		void Button1Click(object sender, EventArgs e)
		{
			string nome = nomeText.Text;
			string endereco = enderecoText.Text;
			string tel = telefoneText.Text;
			
			BDAText.Text += nome + "\t" + endereco + "\t" + tel + "\n";
			BDAText.SaveFile("BDA.txt", RichTextBoxStreamType.PlainText);
		}
		
		void MainFormLoad(object sender, EventArgs e)
		{
			try{
				BDAText.LoadFile("BDA.txt", RichTextBoxStreamType.PlainText);
			}
			catch{
				MessageBox.Show("BDA Ainda nao criado");
			}
		}
		
		void Button2Click(object sender, EventArgs e)//CONSULTA
		{
			int nLinha = int.Parse(linhaText.Text);
			string linhaSelected = BDAText.Lines[nLinha];
			exibir_dados(linhaSelected);
		}
		
		void exibir_dados(string linha){
			string[] dados = linha.Split('\t');
			nomeText.Text = dados[0];
			enderecoText.Text = dados[1];
			telefoneText.Text = dados[2];
		}
		
		void ConsultaNomeClick(object sender, EventArgs e)//Consulta Nome
		{
			string nome = nomeText.Text;
			
			for(int i=0;i<BDAText.Lines.Length;i++){
				string[] dados = BDAText.Lines[i].Split('\t');
				if (dados[0] == nome){
					nomeText.Text = dados[0];
					enderecoText.Text = dados[1];
					telefoneText.Text = dados[2];
					break;
				}
			}
		}
		

	}
}
