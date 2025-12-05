export interface ConversionModel {
    id: number;
    startCurrencyName: string;
    targetCurrencyName: string;
    rate: number;
    conversionDate: Date;
    source: string;
    buyRate:number | null;
  }