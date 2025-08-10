using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPraticoAED
{
    internal class Candidato
    {
        private string nome;
        private double notaRedacao, notaMat, notaLing, notaMedia;
        bool passouNoCurso;
        int curso1, curso2;

        public Candidato(string nome, double notaRedacao, double notaMat, double notaLing, double notaMedia, int curso1, int curso2)
        {
            this.nome = nome;
            this.notaRedacao = notaRedacao;
            this.notaMat = notaMat;
            this.notaLing = notaLing;
            this.notaMedia = notaMedia;
            this.curso1 = curso1;
            this.curso2 = curso2;
            passouNoCurso = false;
        }
        public override string ToString()
        {
            return $"{Nome} {NotaMedia:F2}";
        }
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public double NotaRedacao
        {
            get { return notaRedacao; }
            set { notaRedacao = value; }
        }
        public double NotaMat
        {
            get { return notaMat; }
            set { notaMat = value; }
        }
        public double NotaLing
        {
            get { return notaLing; }
            set { notaLing = value; }
        }
        public double NotaMedia
        {
            get { return notaMedia; }
            set { notaMedia = value; }
        }
        public int Curso1
        {
            get { return curso1; }
            set { curso1 = value; }
        }
        public int Curso2
        {
            get { return curso2; }
            set { curso2 = value; }
        }

        public bool PassouNoCurso
        {
            get { return passouNoCurso; }
            set { passouNoCurso = value; }
        }

    }
}
