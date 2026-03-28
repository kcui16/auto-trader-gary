using AutoTrader.ThirdPartyTradingLib;

namespace AutoTrader
{
    public class StockTrader(TradingBroker tradingBroker)
    {
        public void PriceTick(double price, string ticker)
        {
            //todo 1: when ticker is GOOG and price is less than 200, then use tradingBroker.BuyShare to execute 1 unit
            //todo 2: support multiple tickers with different prices
        }
    }
}