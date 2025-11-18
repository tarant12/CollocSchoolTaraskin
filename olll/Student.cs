using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace olll
{
    public enum EducationStage
    {
        Elementary,  
        Secondary,   
        Higher      
    }
    public class Student
    {
        private static char currentLetter = 'A';

        private string fio;
        private int grade;
        private double performance;
        private EducationStage stage;

        
        public string FIO
        {
            get { return fio; }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("ФИО не может быть пустым");
                fio = value;
            }
        }

        public int Grade
        {
            get => grade;
            private set
            {
                if (value < 1 || value > 11)
                    throw new Exception("Класс должен быть от 1 до 11");
                grade = value;
                UpdateStage();
            }
        }
        public double Performance
        {
            get => performance;
            private set
            {
                if (value < 1 || value > 5)
                    throw new Exception("Успеваемость должна быть от 1 до 5");
                performance = value;
            }
        }
        public EducationStage Stage
        {
            get => stage;
            private set => stage = value;
        }

        public Student()
        {
            FIO = currentLetter.ToString();
            Grade = 1;
            Performance = 5;
            Stage = EducationStage.Elementary;

            
            if (currentLetter < 'Z')
                currentLetter++;
            else
                currentLetter = 'A'; 
        }

        public Student(string fio, int grade, double performance)
        {
            FIO = fio;
            Grade = grade;
            Performance = performance;
            UpdateStage();
        }

        public void Pass()
        {
            if (Grade >= 11)
                throw new Exception("Ученик уже в 11 классе, дальнейший перевод невозможен");

            Grade++;
            UpdateStage();
        }

        private void UpdateStage()
        {
            if (Grade >= 1 && Grade <= 4)
                Stage = EducationStage.Elementary;
            else if (Grade >= 5 && Grade <= 8)
                Stage = EducationStage.Secondary;
            else
                Stage = EducationStage.Higher;
        }
        private string GetStageString()
        {
            switch (Stage)
            {
                case EducationStage.Elementary:
                    return "младшая школа";
                case EducationStage.Secondary:
                    return "средняя школа";
                case EducationStage.Higher:
                    return "старшая школа";
                default:
                    return "неизвестно";
            }
        }

        public override string ToString()
        {
            return $"{FIO}, {GetStageString()}, {Grade} класс, {Performance} балла";
        }

    }
}
