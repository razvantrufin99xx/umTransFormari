/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/26/2025
 * Time: 12:27 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace umTransFormari
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		public class nletstringstringdouble
		{
			public string prefix;
			public string simbol;
			public double valoare;
			public string umexchange;
			
		}
		
		public List<nletstringstringdouble> tabelum = new List<nletstringstringdouble>();
		public List<nletstringstringdouble> tabelumextralungimi = new List<nletstringstringdouble>();
		public List<nletstringstringdouble> tabelumextratimpi = new List<nletstringstringdouble>();
		public List<nletstringstringdouble> tabelumextralungimitolerate = new List<nletstringstringdouble>();
		
		
		public void addsample2()
		{
			addtripletsextralungimitolerate2("noua um", "nou symbol", 0.0000001, "unitatea de schimb");
			addtripletsextralungimitolerate2("noua um2", "nou symbol2", 0.0000001, "unitatea de schimb 2");
		}
		public void addtripletsextralungimitolerate2(string pref, string symb, double v, string umxchg)
		{
			int counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = pref;
			tabelumextralungimi[counter].simbol = symb;
			tabelumextralungimi[counter].valoare = v;
			tabelumextralungimi[counter].umexchange = "umxchg";
		}
		public void addtripletsextralungimitolerate()
		{
			
			int counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "metru";
			tabelumextralungimi[counter].simbol = "M";
			tabelumextralungimi[counter].valoare = 1;
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "foot / picior";
			tabelumextralungimi[counter].simbol = "ft";
			tabelumextralungimi[counter].valoare = 0.30480;
			tabelumextralungimi[counter].umexchange = "metrii";
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "yard ";
			tabelumextralungimi[counter].simbol = "yd";
			tabelumextralungimi[counter].valoare = 0.914399;
			tabelumextralungimi[counter].umexchange = "metrii";
			
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "mila marina RSR";
			tabelumextralungimi[counter].simbol = "milamarina";
			tabelumextralungimi[counter].valoare = 1852;
			tabelumextralungimi[counter].umexchange = "metrii";
			
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "nod";
			tabelumextralungimi[counter].simbol = "nd";
			tabelumextralungimi[counter].valoare = 1852;
			tabelumextralungimi[counter].umexchange = "mila marina per ora";
			
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "mila USA";
			tabelumextralungimi[counter].simbol = "milaSUA";
			tabelumextralungimi[counter].valoare = 1609.347;
			tabelumextralungimi[counter].umexchange = "metrii";
			
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "mila Engleza";
			tabelumextralungimi[counter].simbol = "milaEn";
			tabelumextralungimi[counter].valoare = 1855;
			tabelumextralungimi[counter].umexchange = "metrii";
			
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "an lumina";
			tabelumextralungimi[counter].simbol = "ly";
			tabelumextralungimi[counter].valoare = 945955-10E+15;
			tabelumextralungimi[counter].umexchange = "metrii";
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "an lumina km";
			tabelumextralungimi[counter].simbol = "lykm";
			tabelumextralungimi[counter].valoare = 9.46*10E+9;
			tabelumextralungimi[counter].umexchange = "km";
			
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "parsec";
			tabelumextralungimi[counter].simbol = "parsec";
			tabelumextralungimi[counter].valoare = 3.26;
			tabelumextralungimi[counter].umexchange = "ly";
			
			
			
		}
		
		public void addtripletsextralungimi()
		{
			
			int counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "metru";
			tabelumextralungimi[counter].simbol = "M";
			tabelumextralungimi[counter].valoare = 1;
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "micron";
			tabelumextralungimi[counter].simbol = "u";
			tabelumextralungimi[counter].valoare = 10E-6;

			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "milimicron";
			tabelumextralungimi[counter].simbol = "mu";
			tabelumextralungimi[counter].valoare = 10E-9;
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "angstrom";
			tabelumextralungimi[counter].simbol = "a";
			tabelumextralungimi[counter].valoare = 10E-10;
			
			counter = tabelumextralungimi.Count;
			tabelumextralungimi.Add(new nletstringstringdouble());
			tabelumextralungimi[counter].prefix = "ics";
			tabelumextralungimi[counter].simbol = "X";
			tabelumextralungimi[counter].valoare = 10E-14;
		}
		
		public void addtripletsextratimpi()
		{
			int counter = tabelumextratimpi.Count;
			tabelumextratimpi.Add(new nletstringstringdouble());
			tabelumextratimpi[counter].prefix = "secunda";
			tabelumextratimpi[counter].simbol = "s";
			tabelumextratimpi[counter].valoare = 1;
			
			counter = tabelumextratimpi.Count;
			tabelumextratimpi.Add(new nletstringstringdouble());
			tabelumextratimpi[counter].prefix = "milisecunda";
			tabelumextratimpi[counter].simbol = "ms";
			tabelumextratimpi[counter].valoare = 10E-3;
			
			counter = tabelumextratimpi.Count;
			tabelumextratimpi.Add(new nletstringstringdouble());
			tabelumextratimpi[counter].prefix = "microsecunda";
			tabelumextratimpi[counter].simbol = "us";
			tabelumextratimpi[counter].valoare = 10E-6;
		}
			
		
		public void addtripletsum()
		{
			int counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Exa";
			tabelum[counter].simbol = "E";
			tabelum[counter].valoare = 10E+18;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Peta";
			tabelum[counter].simbol = "P";
			tabelum[counter].valoare = 10E+15;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Tera";
			tabelum[counter].simbol = "T";
			tabelum[counter].valoare = 10E+12;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Giga";
			tabelum[counter].simbol = "G";
			tabelum[counter].valoare = 10E+9;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Mega";
			tabelum[counter].simbol = "M";
			tabelum[counter].valoare = 10E+6;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Miria";
			tabelum[counter].simbol = "ma";
			tabelum[counter].valoare = 10E+4;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Kilo";
			tabelum[counter].simbol = "k";
			tabelum[counter].valoare = 10E+3;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Hecto";
			tabelum[counter].simbol = "h";
			tabelum[counter].valoare = 10E+2;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Deca";
			tabelum[counter].simbol = "da";
			tabelum[counter].valoare = 10E+1;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Unitate";
			tabelum[counter].simbol = "um";
			tabelum[counter].valoare = 1;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "zero";
			tabelum[counter].simbol = "0";
			tabelum[counter].valoare = 0;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Deci";
			tabelum[counter].simbol = "d";
			tabelum[counter].valoare = 10E-1;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Centi";
			tabelum[counter].simbol = "c";
			tabelum[counter].valoare = 10E-2;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Mili";
			tabelum[counter].simbol = "m";
			tabelum[counter].valoare = 10E-3;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Micro";
			tabelum[counter].simbol = "u";
			tabelum[counter].valoare = 10E-6;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Nano";
			tabelum[counter].simbol = "n";
			tabelum[counter].valoare = 10E-9;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Pico";
			tabelum[counter].simbol = "p";
			tabelum[counter].valoare = 10E-12;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Funto";
			tabelum[counter].simbol = "f";
			tabelum[counter].valoare = 10E-15;
			
			counter = tabelum.Count;
			tabelum.Add(new nletstringstringdouble());
			tabelum[counter].prefix = "Atto";
			tabelum[counter].simbol = "a";
			tabelum[counter].valoare = 10E-18;
			
		}
	}
}
