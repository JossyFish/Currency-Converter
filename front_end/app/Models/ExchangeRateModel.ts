export interface ExchangeRateModel {
    baseCurrancyName: string;
    date: string;
    conversions: Record<string, number>;
  } 