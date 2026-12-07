using System;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace PR7_171126
{
    /// <summary>
    /// Функционал приложения (что может делать с пиратом)
    /// </summary>
    public class PiratVM: INotifyPropertyChanged
    {
        private Pirat pirat;                    //Сам пират
        public Pirat Pirat { get => pirat; set { pirat = value; OnPropertyChanged(); } }
        public ICommand Treasure_hunt { get; }  //Поиск сокровищ
        public ICommand Swimming { get; }       //Поплавать
        public ICommand Going_sea { get; }      //Выход в море
        public ICommand Arrange_fight { get; }  //Отправиться в бой
        public ICommand Remove { get; }         //Перезагрузка
        public ICommand Info { get; }           //Сведения о пирате

        public PiratVM()
        {
            Pirat = new Pirat { Name = "Майк Воробей", Ship = "Черная Жемчужина", 
                Treasures = 0, Health = 100, Skill = 0 };

            Treasure_hunt = new RelayCommand(treasure);
            Swimming = new RelayCommand(swim);
            Going_sea = new RelayCommand(sea);
            Arrange_fight = new RelayCommand(fight);
            Remove = new RelayCommand(remove);
            Info = new RelayCommand(info);
        }

        private void treasure()
        {
            //открываем вспомогательное с нужным приветственным текстом окошко,..
            Dialog dialog = new Dialog("Введите количество найденных сокровищ:");
            if (dialog.ShowDialog() == true)
            {
                //через которое изменяем сведения о пирате
                Pirat.Treasures += dialog.N;
                //ограничение на отрицательное значение, т.е. ниже нуля не опустится жизнь
                Pirat.Health = Math.Max(0, Pirat.Health - 5);
                //обнавляем пирата, чтобы изменения "сохранились"
                OnPropertyChanged(nameof(Pirat));               
                MessageBox.Show($"Вы нашли {dialog.N} сокровищ.\nЗдоровье: {Pirat.Health}", 
                    "Найти сокровища");
            }
        }
        //далее по такому же принципу сделаны все остальные команды для кнопок
        private void swim()
        {
            Dialog dialog = new Dialog("Введите длительность плавания целым числом:");
            if (dialog.ShowDialog() == true)
            {
                Pirat.Skill += dialog.N;                        
                Pirat.Health = Math.Max(0, Pirat.Health - 10);  
                OnPropertyChanged(nameof(Pirat));
                MessageBox.Show($"Длительность Вашего плавания составило {dialog.N}." +
                    $"\nЗдоровье: {Pirat.Health}", "Поплавать");
            }
        }

        private void sea()
        {
            Dialog dialog = new Dialog("Введите продолжительность выхода в море целым числом:");
            if (dialog.ShowDialog() == true)
            {
                Pirat.Skill += dialog.N * 10;
                Pirat.Health = Math.Max(0, Pirat.Health - 20); 
                OnPropertyChanged(nameof(Pirat));
                MessageBox.Show($"Продолжительность Вашего выхода в море составило {dialog.N}." +
                    $"\nЗдоровье: {Pirat.Health}", "Выход в море");
            }
        }

        private void fight()
        {
            Random r = new Random();
            if (r.Next(2) == 1)
            {
                Pirat.Skill += 20;
                OnPropertyChanged(nameof(Pirat));
                MessageBox.Show("Поздравляем, Ваш бой был успешен!", "Побывать в бою");
            }
            else
            {
                Pirat.Health = Math.Max(0, Pirat.Health - 30); 
                OnPropertyChanged(nameof(Pirat));
                MessageBox.Show($"К сожалению, Вы потерпели поражение в бою!" +
                    $"\nЗдоровье: {Pirat.Health}", "Побывать в бою");
            }


        }

        private void remove()
        {
            Pirat = new Pirat { Name = "Джек Воробей", Ship = "Черная Жемчужина", 
                Treasures = 0, Health = 100, Skill = 0 };
            MessageBox.Show("Вы успешно перезагрузились, весь Ваш прошлый прогресс был потерян!",
                "Перезагрузка");
        }

        private void info()
        {
            MessageBox.Show( $"Имя: {Pirat.Name}\nКорабль: {Pirat.Ship}\nСокровищ: {Pirat.Treasures}" +
                $"\nЗдоровье: {Pirat.Health}\nОпыт: {Pirat.Skill}", "Состояние капитана");
        }

        //далее свойство для передачи изменений с интерфейса
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) 
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    /// <summary>
    /// Функционирование кнопок (команды)
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action action;
        public RelayCommand(Action a) => action = a;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => action();
        public event EventHandler CanExecuteChanged { add { } remove { } }
    }
}
