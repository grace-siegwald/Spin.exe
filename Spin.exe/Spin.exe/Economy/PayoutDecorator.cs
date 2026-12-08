using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe.Economy
{
    /// <summary>
    /// Base class for every payout decorator. Wraps another IPayout.
    /// Subclasses override BitsPerRotation to change it.
    /// </summary>
    public abstract class PayoutDecorator : IPayout
    {
        /// <summary>The payout this one wraps: a BasePayout or another decorator.</summary>
        protected readonly IPayout inner; // i.e. The thing "inside" the decorator

        protected PayoutDecorator(IPayout inner) // only called by subclasses, so protected
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        /// <summary>By default pay what the wrapped payout pays.</summary>
        public virtual long BitsPerRotation() => inner.BitsPerRotation();
    }
}
