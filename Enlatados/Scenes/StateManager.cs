namespace Enlatados.Scenes
{
    public class StateManager // Singleton
    {
        private IScenesState estado;
        private static StateManager instance;

        private StateManager() { }

        public static StateManager getInstance()
        {
            if (instance == null)
            {
                instance = new StateManager();
            }
            return instance;
        }
       
        public IScenesState GetEstado() => estado;

        public void changeState(States StateID)
        {

            //  Si ya hay un estado activo, lo limpiamos antes de cambiar
            if (estado != null)
            {
                estado.Exit();
            }


            switch (StateID)
            {
                case States.State_Menu:
                    estado = new Enlatados.Scenes.Menu.Menu();
                    break;
                case States.State_Core: 
                    estado = new Enlatados.Scenes.Core.Code.Game();
                    break;
                case States.State_Settings:
                    estado = new Enlatados.Scenes.Settings.Settings();
                    break;
                case States.State_Credits: 
                    estado = new Enlatados.Scenes.Credits.Credits();
                    break;
                case States.State_Results:
                    estado = new Enlatados.Scenes.Results.Results();
                    break;

            }

            estado.Enter();
        }
    }
}