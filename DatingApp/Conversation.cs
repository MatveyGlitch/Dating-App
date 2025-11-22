using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp
{
    public class Conversation
    {
        public User WithUser { get; set; } // собеседник
        public List<string> Messages { get; set; } = new List<string>();

        public DateTime LastMessageDate { get; set; } // вручную обновляется при добавлении сообщений
    }
}
