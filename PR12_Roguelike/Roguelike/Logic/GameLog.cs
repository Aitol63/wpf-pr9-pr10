using System.Collections.ObjectModel;

namespace Roguelike.Logic
{
    public class GameLog
    {
        public ObservableCollection<string> Messages { get; private set; }

        public GameLog()
        {
            Messages = new ObservableCollection<string>();
        }

        public void Add(string message)
        {
            Messages.Add(message);
        }
    }
}
