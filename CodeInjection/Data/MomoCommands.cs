using Momo4Injection.Data.Enums;
using System;

namespace Momo4Injection.Data {
    [Serializable]
    public class MomoCommand {
        public MomoAction Action;
        public double Amount = 0;
    }
}