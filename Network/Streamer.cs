using System.Collections.Generic;
using System.Linq;
using Stock;

namespace Blash
{
    public delegate void StreamerQuotesHandler(TickQuotes tq);

    public class TickQuotes
    {
        private Dictionary<string, SingleQuote> _EquityQuotes = new Dictionary<string, SingleQuote>();

        public void Add(string symbol, SingleQuote quote) => _EquityQuotes[symbol] = quote;

        public SingleQuote Quote(string symbol) =>
            _EquityQuotes.TryGetValue(symbol, out var q) ? q : null;

        public int Count => _EquityQuotes.Count;
    }

    public class StreamerSymbol
    {
        public static Predicate<StreamerSymbol> MatchName(string name) => x => x.Name == name;

        private string _name;
        private int _count;

        public StreamerSymbol(string s)
        {
            _name = s.ToUpper();
            _count = 0;
        }

        public string Name => _name;
        public int Count => _count;
        public void AddSubscription(int number) => _count += number;
    }

    public abstract class Streamer
    {
        protected List<StreamerSymbol> _symbolList;
        protected List<StreamerQuotesHandler> _quotesHandlers;

        public abstract bool Streaming { get; }
        public abstract void Start();
        public abstract void Stop();

        public Streamer()
        {
            _symbolList = new List<StreamerSymbol>();
            _quotesHandlers = new List<StreamerQuotesHandler>();
        }

        protected virtual void SymbolListChanged() { }

        protected virtual void SubscriptionChanged(List<string> addedSymbols, List<string> deletedSymbols) { }

        public void BroadcastTick(TickQuotes tq)
        {
            foreach (var handler in _quotesHandlers)
                handler?.Invoke(tq);
        }

        private static List<string> _getSymbolList(List<StreamerSymbol> symbols) =>
            symbols?.Select(s => s.Name).ToList() ?? new List<string>();

        private static List<string> _findDiffSymbols(List<string> list1, List<string> list2) =>
            list1.Except(list2).ToList();

        private void _raiseSubscriptionChanged(List<string> oldList, List<string> newList) =>
            SubscriptionChanged(_findDiffSymbols(newList, oldList), _findDiffSymbols(oldList, newList));

        public void SetSymbols(string[] Symbols)
        {
            var oldList = _getSymbolList(_symbolList);
            var previousSymbols = _symbolList;

            _symbolList = Symbols?.Length > 0
                ? Symbols.Select(s => new StreamerSymbol(s)).ToList()
                : new List<StreamerSymbol>();

            SymbolListChanged();

            if (previousSymbols == null) return;

            foreach (var symbol in previousSymbols)
                if (symbol.Count > 0) _addSubcription(symbol.Name, symbol.Count, false);

            _raiseSubscriptionChanged(oldList, _getSymbolList(_symbolList));
        }

        private int _addSubcription(string symbol, int num, bool notify)
        {
            var s = _symbolList.Find(StreamerSymbol.MatchName(symbol.ToUpper()));
            if (s == null)
            {
                s = new StreamerSymbol(symbol);
                _symbolList.Add(s);
            }

            bool newSub = s.Count == 0;
            s.AddSubscription(num);

            if (newSub && notify)
                SubscriptionChanged(new List<string> { symbol }, null);

            return s.Count;
        }

        public virtual bool Active => false;

        public int Subscribe(string symbol) => _addSubcription(symbol, 1, true);

        public void Unsubscribe(string symbol)
        {
            if (_symbolList.Count == 0) return;

            var s = _symbolList.Find(StreamerSymbol.MatchName(symbol.ToUpper()));
            if (s == null) return;

            if (s.Count > 0) s.AddSubscription(-1);
            if (s.Count <= 0)
                SubscriptionChanged(null, new List<string> { symbol });
        }

        public void Attach(StreamerQuotesHandler quotesHandler) => _quotesHandlers.Add(quotesHandler);

        public void Detach(StreamerQuotesHandler quotesHandler) => _quotesHandlers.Remove(quotesHandler);

        protected int _Subscribers => _quotesHandlers?.Count ?? 0;

        public void ClearHandlers() => _quotesHandlers.Clear();
    }
}
