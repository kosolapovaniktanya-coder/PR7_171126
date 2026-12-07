using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PR7_171126
{
    /// <summary>
    /// Информация о пирате
    /// </summary>
    public class Pirat: INotifyPropertyChanged
    {
        private string name;                //Имя
        public string Name { get => name; set { if (value != "") { name = value; OnPropertyChanged(); } } }
        private string ship;                //Название корабля
        public string Ship { get => ship; set { if (value != "") { ship = value; OnPropertyChanged(); } } }
        public int Treasures { get; set; }  //Количество найденных сокровищ
        public int Health { get; set; }     //Уровень здоровья
        public int Skill { get; set; }      //Опыт плавания

        //далее свойство для передачи изменений с интерфейса
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) 
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}


