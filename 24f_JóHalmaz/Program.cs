using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24f_JóHalmaz
{
	internal class Program
	{

		class JóHalmaz
		{
			List<int> lista;

			public JóHalmaz()
			{
				lista = new List<int>();
			}

			private JóHalmaz(List<int> rendezett_lista)
			{
				lista = rendezett_lista;
			}


			public void Add(int cucc)
			{
				int i = Helye(cucc);
				if (i == lista.Count || this.lista[i] != cucc)
				{
					this.lista.Insert(i, cucc);
				}
			}

			private int Helye(int cucc)
			{
				int e = 0; // pszeudokódban 1
				int v = lista.Count - 1; // pszeudokódban lista.Hossz
				int k;

				if (lista.Count == 0)
					return 0;

				do
				{
					k = (e + v) / 2;  // pszeudokódban Lefele_kerekit((e+v)/2)

					if (lista[k] < cucc)
					{
						e = k + 1;
					}
					else if (lista[k] > cucc)
					{
						v = k - 1;
					}
				} while (e <= v && lista[k] != cucc);

				return cucc == lista[k] ? k : e;
			}

			public int FindIndex(int cucc)
			{
				int h = Helye(cucc);
				return h < this.lista.Count && this.lista[h] == cucc ? h : -1;
			}

			public bool Contains(int cucc) => lista[Helye(cucc)] == cucc;

			public override string ToString() => "[ " + string.Join(", ", lista) + "]";

			public static JóHalmaz operator +(JóHalmaz A, JóHalmaz B) // Unió
			{
				List<int> eredménylista = new List<int>(A.lista.Count + B.lista.Count);

				int i = 0;
				int j = 0;

				while (i < A.lista.Count && j < B.lista.Count)
				{
					if (A.lista[i] < B.lista[j])
					{
						eredménylista.Add(A.lista[i]);
						i++;
					}
					else if (A.lista[i] > B.lista[j])
					{
						eredménylista.Add(B.lista[j]);
						j++;
					}
					else
					{
						eredménylista.Add(A.lista[i]);
						i++;
						j++;
					}
				}
				// mi igaz akkor, ha idáig eljut a program? 
				// -- i és j közül az egyik kifutott a listájáról

				while (i < A.lista.Count)
				{
					eredménylista.Add(A.lista[i]);
					i++;
				}

				while (j < B.lista.Count)
				{
					eredménylista.Add(B.lista[j]);
					j++;
				}

				return new JóHalmaz(eredménylista);
			}

			public static JóHalmaz operator *(JóHalmaz A, JóHalmaz B) // Metszet
			{
				List<int> eredménylista = new List<int>(A.lista.Count + B.lista.Count);

				int i = 0;
				int j = 0;

				while (i < A.lista.Count && j < B.lista.Count)
				{
					if (A.lista[i] < B.lista[j])
					{
						i++;
					}
					else if (A.lista[i] > B.lista[j])
					{
						j++;
					}
					else
					{
						eredménylista.Add(A.lista[i]);
						i++;
						j++;
					}
				}

				return new JóHalmaz(eredménylista);

			}

			public static JóHalmaz operator -(JóHalmaz A, JóHalmaz B) // Metszet
			{
				List<int> eredménylista = new List<int>(A.lista.Count + B.lista.Count);

				int i = 0;
				int j = 0;

				while (i < A.lista.Count && j < B.lista.Count)
				{
					if (A.lista[i] < B.lista[j])
					{
						eredménylista.Add(A.lista[i]);
						i++;
					}
					else if (A.lista[i] > B.lista[j])
					{
						j++;
					}
					else
					{
						i++;
						j++;
					}
				}

				while (i < A.lista.Count)
				{
					eredménylista.Add(A.lista[i]);
					i++;
				}

				return new JóHalmaz(eredménylista);

			}
		}

			static void Main(string[] args)
		{
			JóHalmaz h = new JóHalmaz();
			h.Add(3);
			h.Add(1);
			h.Add(9);
			h.Add(8);
			h.Add(7);
			h.Add(10);
			h.Add(4);
			h.Add(3);
			h.Add(2);

			Console.WriteLine(h);

			JóHalmaz g = new JóHalmaz();
			g.Add(2);
			g.Add(5);
			g.Add(3);
			g.Add(8);
			g.Add(11);
			g.Add(13);
			g.Add(17);
			Console.WriteLine(g);
			Console.WriteLine(h + g);
			Console.WriteLine(h * g);
			Console.WriteLine(h - g);
			Console.WriteLine(g - h);

		}
	}
}
