namespace Blash.My
{
    internal static class MyProject
    {
        public static class Forms
        {
            public static FMarketDates m_FMarketDates;
            public static FDownload    m_FDownload;
            public static FNew         m_FNew;
            public static FSplit       m_FSplit;
            public static FTools       m_FTools;
            public static FVipHelper   m_FVipHelper;
            public static FSectorRadar m_FSectorRadar;
            public static FStockRadar  m_FStockRadar;
            public static FWatchList   m_FWatchList;
            public static FPort        m_FPort;
            public static FPnL         m_FPnL;
            public static FTrackPad    m_FTrackPad;
            public static FServer      m_FServer;
            public static FShutdown    m_FShutdown;
            public static FMarketTracker m_FMarketTracker;
            public static FOrder       m_FOrder;
            public static FOption      m_FOption;
            public static FPriceLevels m_FPriceLevels;

            public static FMarketDates   FMarketDates   => m_FMarketDates   ??= new FMarketDates();
            public static FDownload      FDownload      => m_FDownload      ??= new FDownload();
            public static FNew           FNew           => m_FNew           ??= new FNew();
            public static FSplit         FSplit         => m_FSplit         ??= new FSplit();
            public static FTools         FTools         => m_FTools         ??= new FTools();
            public static FVipHelper     FVipHelper     => m_FVipHelper     ??= new FVipHelper();
            public static FSectorRadar   FSectorRadar   => m_FSectorRadar   ??= new FSectorRadar();
            public static FStockRadar    FStockRadar    => m_FStockRadar    ??= new FStockRadar();
            public static FWatchList     FWatchList     => m_FWatchList     ??= new FWatchList();
            public static FPort          FPort          => m_FPort          ??= new FPort();
            public static FPnL           FPnL           => m_FPnL           ??= new FPnL();
            public static FTrackPad      FTrackPad      => m_FTrackPad      ??= new FTrackPad();
            public static FServer        FServer        => m_FServer        ??= new FServer();
            public static FShutdown      FShutdown      => m_FShutdown      ??= new FShutdown();
            public static FMarketTracker FMarketTracker => m_FMarketTracker ??= new FMarketTracker();
            public static FOrder         FOrder         => m_FOrder         ??= new FOrder();
            public static FOption        FOption        => m_FOption        ??= new FOption();
            public static FPriceLevels   FPriceLevels   => m_FPriceLevels   ??= new FPriceLevels();
        }
    }
}
