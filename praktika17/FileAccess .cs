using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika17
{
    [Flags]
    public enum FileAccess
    {
        None = 0, Read = 1, Write = 2, Execute = 4
    }
    struct File
    {
        public FileAccess Permission;
        public File(FileAccess permission)
        {
            Permission = permission;
        }
        public bool CanRead()
        {
            return (Permission & FileAccess.Read) == FileAccess.Read;
        }
        public bool CanWrite()
        {
            return (Permission & FileAccess.Write) == FileAccess.Write;
        }

    }

}
