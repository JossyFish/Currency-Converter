'use client';
import { useState, useEffect} from 'react';
import {Converter} from "./Components/Converter";
import { OptionalInfoPanel } from "./Components/OptionalInfoPanel";
import { ConversionModel } from "./Models/ConversionModel";
import { ExchangeRateModel } from './Models/ExchangeRateModel';
import {GetCurrenciesConversions, UpdateData} from "./Middlewares/currency"
import { CurrencyRatio } from './Models/CurrencyRatio';
import  './currency.css';
import { Chart } from './Components/Chart';

export default function Home() {
  const [conversions, setConversions] = useState<ExchangeRateModel[]>([]); 
  const [oldestDate, setOldestDate] = useState<string>("");

  useEffect(() => {
    const fetchConversions = async () => {
      const now = new Date();
      const year = now.getFullYear();
      const month = String(now.getMonth() + 1).padStart(2, '0');
      const day = String(now.getDate()).padStart(2, '0');
      const todayWithSpecificTime = `${year}-${month}-${day} 23:59:59`;
      const conversions = await GetCurrenciesConversions(todayWithSpecificTime);
      setConversions(conversions);
    };
    const updateData = async () => {
      await UpdateData();
    };
   
    fetchConversions();
    updateData();
  }, []); 

  useEffect(()=> {
    const findOldestDate = () =>{
      if (conversions.length === 0) {
        return null; 
      }
      let oldestDate: Date | null = null;
      let oldestDateString: string = "";
    
      for (const rate of conversions) {
        const currentDate = new Date(rate.date);
    
        if (oldestDate === null || currentDate < oldestDate) {
            oldestDate = currentDate
            oldestDateString = rate.date
        }
      }
      setOldestDate(oldestDateString);
    };
    findOldestDate();
  }, [conversions]);


  return (
    <div>
      <div className="containerInfo-Header">
      <p className = "converterInfoTitle">Конвертер валют</p>
      <p className = "converterExtraInfoTitle">По курсу Национального банка Республики Беларусь</p>
      </div>
      <div className="container">
        <Converter isCrypto={false}/>
        <OptionalInfoPanel isCrypto={false}/>
      </div>
      <div className="info-container">
        <div className="info-icon">i</div>
        <div className="info-text">
            В конвертации используется среднерыночный курс. Данные предназначены только для информационных целей. Тариф имеет не соответсвия с фактическим.
        </div>
      </div>
      <div className="curranciesContainerInfo">
        <p className="conversionsInfoTitle">Текущие курсы валют</p>
        <p className="conversionsInfoSubtitle">Данные предоставлены НЦ РБ, сайтом Freecurrency Api и Alfa Bank.</p>
      </div>
    
      <div className="curranciesContainer">
        <div className="curranciesTable-Header">
          <div className="tableHeaderItem">Название</div>
          <div className="tableHeaderItem">USD</div>
          <div className="tableHeaderItem">CNY</div>
          <div className="tableHeaderItem">EUR</div>
          <div className="tableHeaderItem">GBP</div>
          <div className="tableHeaderItem">PLN</div>
          <div className="tableHeaderItem">RUB</div>
          <div className="tableHeaderItem">BYN</div>
        </div>
      <div className="curranciesTable">
        {conversions.map((group: ExchangeRateModel) => {
          const multiplier = CurrencyRatio[group.baseCurrancyName] || 1; 
          const imagePath = `/static/${group.baseCurrancyName}.png`;
          return (
            <div key={group.baseCurrancyName} className="tableRow">
              <div className="tableItem">
              <img src={imagePath} className="baseCurrencyIcon" />
                <span className="baseCurrencyName">
                  {group.baseCurrancyName}
                </span>
                <span className="baseCurrencyMultiplier">
                  {multiplier}
                </span>
                <span className="currencyValue USD">
                {((group.conversions['USD'] || 0) === 0 ? 1 : (group.conversions['USD'] * multiplier)).toFixed(2)}
              </span>
              <span className="currencyValue CNY">
                {((group.conversions['CNY'] || 0) === 0 ? 1 : (group.conversions['CNY'] * multiplier)).toFixed(2)}
              </span>
              <span className="currencyValue EUR">
                {((group.conversions['EUR'] || 0) === 0 ? 1 : (group.conversions['EUR'] * multiplier)).toFixed(2)}
              </span>
              <span className="currencyValue GBP">
                {((group.conversions['GBP'] || 0) === 0 ? 1 : (group.conversions['GBP'] * multiplier)).toFixed(2)}
              </span>
              <span className="currencyValue PLN">
                {((group.conversions['PLN'] || 0) === 0 ? 1 : (group.conversions['PLN'] * multiplier)).toFixed(2)}
              </span>
              <span className="currencyValue RUB">
                {((group.conversions['RUB'] || 0) === 0 ? 1 : (group.conversions['RUB'] * multiplier)).toFixed(2)}
              </span>
              <span className="currencyValue BYN">
                {((group.conversions['BYN'] || 0) === 0 ? 1 : (group.conversions['BYN'] * multiplier)).toFixed(2)}
              </span>
              </div>
            </div>
          );
        })}
      </div>
      <div className="scheduleContainerDate">
        <p className="exchangeDate">Курсы валют по состоянию на {oldestDate}</p>
      </div>
      <div className="scheduleContainerInfo">
        <p className="scheduleInfoTitle">График изменения валют</p>
        <p className="scheduleInfoSubtitle">Анализируйте историю изменений валют, чтобы понимать, как различные экономические явления влияют на ваши финансовые операции.</p>
      </div>
      <div className='scheduleContainer'>
        <Chart isCrypto={false}/>
      </div>
      <div className='footer'>
        <p className='footerTitle'>© 2024 Конвертер валют </p>
      </div>
      </div>
    </div>
  );
}
