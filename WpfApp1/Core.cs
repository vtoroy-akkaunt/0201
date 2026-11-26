using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1 {
    internal class Core {
        public static PVeloEntities Db = new PVeloEntities();
        public static User currentUser = null;
        public static MainWindow MainWindow = null;
    }
}
