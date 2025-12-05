import {GetDateCurrenciesConversions, GetCurrenciesList, GetCryptoCurrenciesList, ConvertCurrency, GetAlfaBankConversions,
        GetPopularCryptoConversions, GetStatistics, GetCryptoCurrenciesConversions, GetDataJson, CheckDateUpdate, UpdateAllData} from "../Services/currency"

export const GetCurrenciesConversions = async (date:string) =>{
    var conversions = await GetDateCurrenciesConversions(date);
    return conversions;
};

export const GetCryptoConversions = async (date:string) =>{
    var conversions = await GetCryptoCurrenciesConversions(date);
    return conversions;
};

export const GetCurrencies = async () =>{
    var currencies = await GetCurrenciesList();
    return currencies;
};

export const GetCryptoCurrencies = async () =>{
    var currencies = await GetCryptoCurrenciesList();
    return currencies;
};

export const Convert = async (startCurrencyName:string, targetCurrencyName:string, amount:number, date:string) =>{
    var currencies = await ConvertCurrency({startCurrencyName,targetCurrencyName,amount,date});
    return currencies;
};

export const GetAlfaConversions = async () =>{
    var currencies = await GetAlfaBankConversions();
    return currencies;
};

export const GetPopularConversions = async () =>{
    var currencies = await GetPopularCryptoConversions();
    return currencies;
};

export const GetGraphPoints = async (targetCurrencyName:string,relativeCurrencyName:string) =>{
    var currencies = await GetStatistics(targetCurrencyName,relativeCurrencyName);
    return currencies;
};

export const GetJsonFile = async (date:string) => {
    var file = await GetDataJson(date);
    return file;
};

export const UpdateData = async () => {
    var isUpdated = await CheckDateUpdate();
    if(!isUpdated){
        await UpdateAllData();
    }
};

