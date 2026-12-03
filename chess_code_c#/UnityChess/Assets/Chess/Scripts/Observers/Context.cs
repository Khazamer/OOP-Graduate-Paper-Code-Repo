namespace OOADChess.Observers
{
    // Java: observers/Context.java (Builder pattern).
    // Java `public final` fields become get-only auto-properties.
    public class Context
    {
        public bool SuccessfulMove { get; }
        public bool IsCapture { get; }
        public bool IsCheck { get; }
        public bool IsCastle { get; }
        public bool IsMate { get; }
        public bool IsPromote { get; }
        public string StartLocation { get; }
        public string EndLocation { get; }

        private Context(Builder builder)
        {
            SuccessfulMove = builder.successfulMove;
            IsCapture = builder.isCapture;
            IsCheck = builder.isCheck;
            IsCastle = builder.isCastle;
            IsMate = builder.isMate;
            StartLocation = builder.startLocation;
            EndLocation = builder.endLocation;
            IsPromote = builder.isPromote;
        }

        public static Builder CreateBuilder() => new Builder();

        public override string ToString() => EndLocation + StartLocation;

        // In Java the outer class can read the nested Builder's private fields.
        // In C# access only flows inward (Builder can call Context's private
        // constructor, but Context cannot read Builder's privates), so the
        // fields are `internal` instead of `private`.
        public class Builder
        {
            internal bool successfulMove; // no
            internal bool isCapture;      // yes - done
            internal bool isCheck;        // yes - done
            internal bool isCastle;       // yes
            internal bool isMate;         // no
            internal string startLocation; // yes - done
            internal string endLocation;   // yes - done
            internal bool isPromote;      // yes - done

            public Builder StartLocation(string startLocation) { this.startLocation = startLocation; return this; }

            public Builder EndLocation(string endLocation) { this.endLocation = endLocation; return this; }

            public Builder IsCapture(bool isCapture) { this.isCapture = isCapture; return this; }

            public Builder IsCheck(bool isCheck) { this.isCheck = isCheck; return this; }

            public Builder IsCastle(bool isCastle) { this.isCastle = isCastle; return this; }

            public Builder IsMate(bool isMate) { this.isMate = isMate; return this; }

            public Builder SuccessfulMove(bool successfulMove) { this.successfulMove = successfulMove; return this; }

            public Builder IsPromote(bool isPromote) { this.isPromote = isPromote; return this; }

            public Context Build() => new Context(this);
        }
    }
}
