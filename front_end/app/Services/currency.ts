import { GraphHelpers } from "next/dist/compiled/webpack/webpack";
import { ConversionModel } from "../Models/ConversionModel";
import { ExchangeRateModel } from "../Models/ExchangeRateModel";
import { ExchangeCryptoRateModel } from "../Models/ExchangeCryptoRateModel";
import { GraphPoints } from "../Models/GraphPoints";

export interface ConversionsRequest{
    date:string;
    isCrypto:boolean;
}

export interface ConvertCurrencyRequest{
  startCurrencyName:string;
  targetCurrencyName:string;
  amount:number;
  date:string;
}


export const GetDateCurrenciesConversions = async (date:string)=>{
    const response = await fetch(`https://localhost:7217/api/Currencies/getExchangeRate?date=${date}`, {
        method: "GET",
        headers: {
          "content-type": "application/json",
        }
      });
    
      if (response.ok) {
        const conversions: ExchangeRateModel[] = await response.json(); 
        return conversions; 
      } else {
        return [];
      }
};

export const GetCryptoCurrenciesConversions = async (date:string)=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/getExchangeCryptoRate?date=${date}`, {
      method: "GET",
      headers: {
        "content-type": "application/json",
      }
    });
  
    if (response.ok) {
      const conversions: ExchangeCryptoRateModel[] = await response.json(); 
      return conversions; 
    } else {
      return [];
    }
};

export const GetCurrenciesList = async ()=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/getCurrencies`, {
    method: "GET",
    headers: {
      "content-type": "application/json",
    }
  });
  if (response.ok) {
    const currencies: string[] = await response.json(); 
    return currencies; 
  } else {
    return [];
  }
};

export const GetCryptoCurrenciesList = async ()=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/getCryptoCurrencies`, {
    method: "GET",
    headers: {
      "content-type": "application/json",
    }
  });
  if (response.ok) {
    const currencies: string[] = await response.json(); 
    return currencies; 
  } else {
    return [];
  }
};

export const ConvertCurrency = async (request:ConvertCurrencyRequest)=>{
  const response = await fetch("https://localhost:7217/api/Currencies/convert", {
    method: "POST",
    headers: {
      "content-type": "application/json",
    },
    body: JSON.stringify(request),
  });
  if (response.ok) {
    const value = await response.json(); 
    return value; 
  } else {
    return 0;
  }
};


export const GetAlfaBankConversions = async ()=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/getAlfabankConversions`, {
    method: "GET",
    headers: {
      "content-type": "application/json",
    }
  });
  if (response.ok) {
    const currencies: ConversionModel[] = await response.json(); 
    return currencies; 
  } else {
    return [];
  }
};

export const GetPopularCryptoConversions = async ()=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/getPopularCryptoConversions`, {
    method: "GET",
    headers: {
      "content-type": "application/json",
    }
  });
  if (response.ok) {
    const currencies: ConversionModel[] = await response.json(); 
    return currencies; 
  } else {
    return [];
  }
};

export const GetStatistics = async (targetCurrencyName:string,relativeCurrencyName:string)=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/getGraphPoints?targetCurrencyName=${targetCurrencyName}&relativeCurrencyName=${relativeCurrencyName}`, {
    method: "POST",
    headers: {
      "content-type": "application/json",
    }
  });
  if (response.ok) {
    const data: GraphPoints = await response.json(); 
    return data; 
  } else {
    return null;
  }
};

export const GetDataJson = async (date:string)=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/getDataJson?date=${date}`, {
    method: "GET",
    headers: {
      "content-type": "application/json",
    }
  });
  if (response.ok) {
    const data = await response.json(); 
    return data; 
  } else {
    return null;
  }
};

export const CheckDateUpdate = async ()=>{
  const response = await fetch(`https://localhost:7217/api/Currencies/checkDateUpdate`, {
    method: "GET",
    headers: {
      "content-type": "application/json",
    }
  }); 
  if (response.ok) {
    const result = await response.json(); 
    return result; 
  } else {
    return null;
  }
};

export const UpdateAllData = async ()=>{
  await fetch(`https://localhost:7217/api/Currencies/updateAllData`, {
    method: "POST",
    headers: {
      "content-type": "application/json",
    }
  }); 
};