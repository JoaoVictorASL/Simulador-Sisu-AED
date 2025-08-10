using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TrabalhoPraticoAED
{
    internal class Program
    {
        static void MergeSort(Candidato[] array, int esq, int dir)
        {
            if (esq < dir)
            {
                int meio = (esq + dir) / 2;
                MergeSort(array, esq, meio);
                MergeSort(array, meio + 1, dir);
                Intercalar(array, esq, meio, dir);
            }
        }
        static void Intercalar(Candidato[] array, int esq, int meio, int dir)
        {
            int nEsq = meio - esq + 1;
            int nDir = dir - meio;
            Candidato[] arrayEsq = new Candidato[nEsq+1];
            Candidato[] arrayDir = new Candidato[nDir + 1];
            arrayEsq[nEsq] = new Candidato(" ", double.MinValue, 0, 0, double.MinValue, 0, 0);
            arrayDir[nDir] = new Candidato(" ", double.MinValue, 0, 0, double.MinValue, 0, 0);
            for (int i = 0; i < nEsq; i++)
            {
                arrayEsq[i] = array[esq+i];
            }
            for (int i = 0; i < nDir; i++)
            {
                arrayDir[i] = array[meio + i+1];
            }
            int iDir = 0, iEsq = 0;
            for(int i = esq; i <= dir; i++)
            {
                if (arrayEsq[iEsq].NotaMedia > arrayDir[iDir].NotaMedia)
                {
                    array[i] = arrayEsq[iEsq++];
                }
                else if (arrayEsq[iEsq].NotaMedia < arrayDir[iDir].NotaMedia)
                {
                    array[i] = arrayDir[iDir++];
                }
                else
                {
                    if (arrayEsq[iEsq].NotaRedacao >= arrayDir[iDir].NotaRedacao)
                    {
                        array[i] = arrayEsq[iEsq++];
                    }
                    else
                    {
                        array[i] = arrayDir[iDir++];
                    }
                }
            }  
        }
        static void EscreverSalvar(StreamWriter arqSaida, string escrita)
        {
            Console.WriteLine(escrita);
            arqSaida.WriteLine(escrita);
        }
        static void EscreverSaida(Dictionary<int, Curso> listaCursos, StreamWriter arqSaida)
        {
            foreach (KeyValuePair<int, Curso> par in listaCursos)
            {
                EscreverSalvar(arqSaida, $"{par.Value.NomeCurso} {par.Value.NotaDeCorte}");
                EscreverSalvar(arqSaida, "Selecionados");
                foreach (Candidato c in par.Value.CandidatosSelecionados)
                {
                    EscreverSalvar(arqSaida, $"{c.Nome} {c.NotaMedia}");
                }
                EscreverSalvar(arqSaida,"Fila de Espera");
                par.Value.FilaEspera.Mostrar(arqSaida);
                EscreverSalvar(arqSaida, "");
            }
        }
        static void Main(string[] args)
        {
            int quantCursos = 0, quantCandidatos = 0, countLinhas = 1, candidatoAtual = 0;
            string linhaArquivo;

            Candidato aluno;
            Curso curso;
            Dictionary<int, Curso> listaCursos = new Dictionary<int, Curso>();
            Candidato [] candidatosTotais = null;
            try
            {
                StreamReader arquivoEntrada = new StreamReader("entrada1.txt", Encoding.UTF8);
                linhaArquivo = arquivoEntrada.ReadLine();

                while (linhaArquivo != null)
                {

                    string[] informacoesArq = new string[6];
                    informacoesArq = linhaArquivo.Split(';');
                    if (countLinhas == 1)
                    {
                        quantCursos = int.Parse(informacoesArq[0]);
                        quantCandidatos = int.Parse(informacoesArq[1]);
                        candidatosTotais = new Candidato[quantCandidatos];
                    }
                    else if (countLinhas > 1 && countLinhas <= quantCursos + 1)
                    {
                        int codCurso = int.Parse(informacoesArq[0]);
                        string nomeCurso = informacoesArq[1];
                        int quantVagas = int.Parse(informacoesArq[2]);
                        curso = new Curso(codCurso, nomeCurso, quantVagas);
                        listaCursos.Add(curso.CodCurso, curso);
                    }
                    else if (countLinhas > quantCursos + 1 && countLinhas <= quantCursos + quantCandidatos + 1)
                    {
                        string nome = informacoesArq[0];
                        double notaRed = double.Parse(informacoesArq[1]);
                        double notaLing = double.Parse(informacoesArq[2]);
                        double notaMat = double.Parse(informacoesArq[3]);
                        int codCurso1 = int.Parse(informacoesArq[4]);
                        int codCurso2 = int.Parse(informacoesArq[5]);
                        double notaMedia = Math.Round(((notaRed + notaLing + notaMat) / 3), 2);
                        aluno = new Candidato(nome, notaRed, notaMat, notaLing, notaMedia, codCurso1, codCurso2);
                        candidatosTotais[candidatoAtual]= aluno;
                        candidatoAtual++;
                    }
                    linhaArquivo = arquivoEntrada.ReadLine();
                    countLinhas++;
                }
                arquivoEntrada.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Erro ao ler arquivo: " + e.Message);
            }
            MergeSort(candidatosTotais, 0, candidatosTotais.Length - 1);
            foreach (Candidato c in candidatosTotais)
            {
                Curso curso1 = listaCursos[c.Curso1];
                Curso curso2 = listaCursos[c.Curso2];
                if (!curso1.AdicionarCandidatosSelecionados(c))
                {
                    curso1.FilaEspera.Inserir(c);
                    if (!curso2.AdicionarCandidatosSelecionados(c))
                    {
                        curso2.FilaEspera.Inserir(c);
                    }
                }
            }
            try
            {
                StreamWriter arqSaida = new StreamWriter("saida.txt", false, Encoding.UTF8);
                EscreverSaida(listaCursos, arqSaida);
                arqSaida.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
            Console.ReadLine();
        }
    }
}