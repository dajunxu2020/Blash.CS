using Stock;

namespace Blash
{
    public class IBStreamer : Streamer
    {
        private IBClient _client;

        public IBStreamer(IBClient client)
        {
            _client = client;
        }

        public override bool Active => _client.IsConected();

        public override bool Streaming =>
            _symbolList is not null && _symbolList.Count > 0 && _client.IsConected();

        public override void Start() { }

        public override void Stop()
        {
            foreach (StreamerSymbol s in _symbolList)
                _client.Unsubscribe(s.Name);
            _symbolList = new List<StreamerSymbol>();
        }

        protected override void SubscriptionChanged(List<string> addedSymbols, List<string> deletedSymbols)
        {
            if (deletedSymbols is not null)
                foreach (string s in deletedSymbols)
                    _client.Unsubscribe(s);

            if (addedSymbols is not null)
                foreach (string s in addedSymbols)
                    _client.Subscribe(s);
        }
    }
}
