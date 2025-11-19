using System;

namespace SimpleInterfaceApp.DataAccess
{
    interface ICrudable
    {
        void Create();
        void Read();
        void Update();
        void Delete();

    }
}
