using System;

namespace AutoTrader.ThirdPartyTradingLib {
    public sealed class TradingBroker {
        private static readonly Lazy<TradingBroker> _instance = new Lazy<TradingBroker>(() => new TradingBroker());
        public static TradingBroker Instance => _instance.Value;

        private TradingBroker() { }

        public void BuyShare(string ticker, int quantity) {
            Console.WriteLine($"[TradingBroker] Executing buy order: {quantity} share(s) of {ticker}");
        }
    }
}