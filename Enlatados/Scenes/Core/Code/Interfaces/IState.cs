using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enlatados.Scenes.Core.Code.Interfaces
{
    public interface IState
    {

        public void Enter();
        public void Exit();
        public void ChangeState();
    }
}
