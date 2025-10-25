using OOPAssig.Moudel;

namespace OOPAssig
{
    internal class controllar
    {
        private IDevice light;

        public controllar(IDevice light)
        {
            this.light = light;
        }
    }
}