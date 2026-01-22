namespace ReactionMachine
{
    class ReactionController : IController
    {
        // Time allocation
        const int MIN_TIMER = 100;
        const int MAX_TIMER = 250;
        const int MAX_GAME = 200;
        const int TIME_OUT = 300;
        const int MAX_READY = 1000;
        const int TIME_RESULT = 500;
        const int MAX_NUM_GAMES = 3;
        const double TICKS_PER_SECOND = 100.0;
        // Instance variables
        private State state;
        private IGui Gui;
        private IRandom random;
        private int numTicks;
        private int numGames;
        private int play_time;
        // Methods
        public void Init()
        {
            state = new Start(this);
        }
        public void Connect(IGui Gui, IRandom random)
        {
            this.Gui = Gui;
            this.random = random;
            Init();
        }
        private void ChangeState(State state)
        {
            this.state = state;
        }
        public void CoinInserted()
        {
            state.CoinInserted();
        }
        public void GoStopPressed()
        {
            state.GoStopPressed();
        }
        public void Tick()
        {
            state.Tick();
        }
        // State class - Abstract
        abstract class State
        {
            // Controller
            protected ReactionController controller;
            // Base Constructor
            public State(ReactionController controller)
            {
                this.controller = controller;
            }
            // Abstract Methods
            public abstract void CoinInserted();
            public abstract void GoStopPressed();
            public abstract void Tick();
        }
        class Start : State
        {
            // Constructor
            public Start(ReactionController controller) : base(controller)
            {
                controller.Gui.SetDisplay("Insert coin");
                controller.numGames = 0;
                controller.play_time = 0;
            }
            // Methods - State changes to Ready
            public override void CoinInserted()
            {
                controller.ChangeState(new Ready(controller));
            }
            // Methods - State remains
            public override void GoStopPressed() { }
            public override void Tick() { }
        }
        class Ready : State
        {
            // Constructor
            public Ready(ReactionController controller) : base(controller)
            {
                controller.Gui.SetDisplay("Press GO!");
            }
            // Methods - State changes to Wait
            public override void GoStopPressed()
            {
                controller.ChangeState(new Wait(controller));
            }
            // Methods - State changes to Start
            public override void Tick()
            {
                controller.numTicks++;
                if (controller.numTicks == MAX_READY) controller.ChangeState(new Start(controller));
            }
            // Methods - State remains
            public override void CoinInserted() { }
        }
        class Wait : State
        {
            // Instance variable
            private int timer;
            // Constructor
            public Wait(ReactionController controller) : base(controller)
            {
                controller.Gui.SetDisplay("Wait...");
                controller.numTicks = 0;
                timer = controller.random.GetRandom(MIN_TIMER, MAX_TIMER);
            }
            // Methods - State changes to Run
            public override void Tick()
            {
                controller.numTicks++;
                if (controller.numTicks == timer)
                {
                    controller.numGames++;
                    controller.ChangeState(new Run(controller));
                }
            }
            // Methods - State changes to Start
            public override void GoStopPressed()
            {
                controller.ChangeState(new Start(controller));
            }
            // Methods - State remains
            public override void CoinInserted() { }
        }
        class Run : State
        {
            // Constructor
            public Run(ReactionController controller) : base(controller)
            {
                controller.Gui.SetDisplay("0.00");
                controller.numTicks = 0;
            }
            // Methods - State changes to Done
            public override void Tick()
            {
                controller.numTicks++;
                controller.Gui.SetDisplay((controller.numTicks / TICKS_PER_SECOND).ToString("0.00"));
                if (controller.numTicks == MAX_GAME)
                {
                    controller.play_time += controller.numTicks;
                    controller.ChangeState(new Done(controller));
                }
            }
            public override void GoStopPressed()
            {
                controller.play_time += controller.numTicks;
                controller.ChangeState(new Done(controller));
            }
            // Methods - State remains
            public override void CoinInserted() { }
        }
        class Done : State
        {
            // Constructor
            public Done(ReactionController controller) : base(controller)
            {
                controller.numTicks = 0;
            }
            // Methods - Check 3 Games
            private void check_numGames()
            {
                if (controller.numGames == MAX_NUM_GAMES)
                {
                    controller.ChangeState(new Result(controller));
                }
                else
                {
                    controller.ChangeState(new Wait(controller));
                }
            }
            // Methods - State changes (based on the condition)
            public override void Tick()
            {
                controller.numTicks++;
                if (controller.numTicks == TIME_OUT)
                {
                    check_numGames();
                }
            }
            public override void GoStopPressed()
            {
                check_numGames();
            }
            // Methods - State remains
            public override void CoinInserted() { }
        }
        class Result : State
        {
            // Constructor
            public Result(ReactionController controller) : base(controller)
            {
                controller.Gui.SetDisplay("Average Time: " + ((controller.play_time / TICKS_PER_SECOND) / controller.numGames).ToString("0.00"));
                controller.numTicks = 0;
            }
            // Methods - State changes to Start
            public override void Tick()
            {
                controller.numTicks++;
                if (controller.numTicks == TIME_RESULT)
                {
                    controller.ChangeState(new Start(controller));
                }
            }
            public override void GoStopPressed()
            {
                controller.ChangeState(new Start(controller));
            }
            // Methods - State remains
            public override void CoinInserted() { }
        }
    }
}
