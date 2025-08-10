using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPraticoAED
{
    internal class Curso
    {
        private string nomeCurso;
        private int codCurso, quantVagas, alunosAprovados;
        double notaDeCorte;
        private Fila<Candidato> filaEspera;
        private List<Candidato> candidatosSelecionados;
        public Curso(int codCurso, string nomeCurso, int quantVagas)
        {
            this.codCurso = codCurso;
            this.nomeCurso = nomeCurso;
            this.quantVagas = quantVagas;
            notaDeCorte = 0;
            filaEspera = new Fila<Candidato>();
            candidatosSelecionados = new List<Candidato>();
            alunosAprovados = 0;
        }
        public bool AdicionarCandidatosSelecionados(Candidato candidato)
        {
            if (alunosAprovados < quantVagas)
            {
                candidatosSelecionados.Add(candidato);
                alunosAprovados++;
                notaDeCorte = candidato.NotaMedia;
                return true;
            }
            return false;
        }

        public string NomeCurso
        {
            get { return nomeCurso; }
            set { nomeCurso = value; }
        }

        public int CodCurso
        {
            get { return codCurso; }
            set { codCurso = value; }
        }

        public int QuantVagas
        {
            get { return quantVagas; }
            set { quantVagas = value; }
        }

        public double NotaDeCorte
        {
            get { return notaDeCorte; }
            set { notaDeCorte = value; }
        }
        public List<Candidato> CandidatosSelecionados
        {
            get { return candidatosSelecionados; }
            set { candidatosSelecionados = value; }
        }

        public Fila<Candidato> FilaEspera
        {
            get { return filaEspera; }
            set { filaEspera = value; }
        }
    }
}

