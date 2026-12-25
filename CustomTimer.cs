using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace TimeOutino
{
    /// <summary>
    /// Timer a conto alla rovescia con tick al secondo, basato su <see cref="Timer"/>.
    /// </summary>
    internal class CustomTimer
    {
        // Un tick arriva sempre un po' in ritardo: si scala il tempo passato davvero, non un secondo fisso.
        // Oltre questo limite il PC era sospeso, e quel tempo non conta.
        private static readonly TimeSpan MassimoPerTick = TimeSpan.FromSeconds(5);

        private readonly Stopwatch dallUltimoTick = new Stopwatch();
        private readonly Timer timer;
        private TimeSpan remaining = TimeSpan.Zero;
        private TimeSpan total = TimeSpan.Zero;

        public CustomTimer()
        {
            timer = new Timer
            {
                Interval = (int)TimeSpan.FromSeconds(1).TotalMilliseconds
            };
            timer.Tick += OnTick;

            InTimeEvent = isFinished => { };
        }

        /// <summary>
        /// Invocato a ogni tick; il parametro indica se il conto alla rovescia è arrivato a zero.
        /// </summary>
        public Action<bool> InTimeEvent { get; set; }

        public bool Running => timer.Enabled;

        /// <summary>Percentuale di tempo ancora da scorrere (0-100).</summary>
        public double Percentage =>
            total.TotalSeconds <= 0 ? 0 : remaining.TotalSeconds / total.TotalSeconds * 100;

        public override string ToString() => TimeSpan.FromSeconds(Math.Ceiling(remaining.TotalSeconds)).ToString(@"hh\:mm\:ss");

        public void StartTimer(TimeSpan time)
        {
            remaining = time;
            total = time;
            dallUltimoTick.Restart();
            timer.Interval = ProssimoTick();

            if (!Running)
                timer.Start();
        }

        public void Stop() => timer.Stop();

        /// <summary>Un secondo, o meno se manca meno: così la fine arriva puntuale.</summary>
        private int ProssimoTick() => (int)Math.Clamp(remaining.TotalMilliseconds, 1, 1000);

        private void OnTick(object sender, EventArgs e)
        {
            TimeSpan passato = dallUltimoTick.Elapsed;
            dallUltimoTick.Restart();
            remaining -= passato < MassimoPerTick ? passato : MassimoPerTick;
            bool finished = remaining.TotalMilliseconds <= 0;

            if (finished)
            {
                remaining = TimeSpan.Zero;
                timer.Stop();
            }
            else
            {
                timer.Interval = ProssimoTick();
            }

            InTimeEvent(finished);
        }
    }
}
