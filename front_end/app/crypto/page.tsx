'use client';
import { useState, useEffect, useLayoutEffect } from 'react';
import {Converter} from "../Components/Converter";
import { OptionalInfoPanel } from "../Components/OptionalInfoPanel";
import { ConversionModel } from "../Models/ConversionModel";
import { ExchangeRateModel } from '../Models/ExchangeRateModel';
import {GetCryptoConversions } from "../Middlewares/currency"
import { CurrencyRatio } from '../Models/CurrencyRatio';
import  '../currency.css';
import { Button } from 'antd';
import { Chart } from '../Components/Chart';
import { ExchangeCryptoRateModel } from '../Models/ExchangeCryptoRateModel';

export default function Crypto() {
  const [conversions, setConversions] = useState<ExchangeCryptoRateModel[]>([]); 
  const [oldestDate, setOldestDate] = useState<string>("");

  useEffect(() => {
    const fetchConversions = async () => {
      const now = new Date();
      const year = now.getFullYear();
      const month = String(now.getMonth() + 1).padStart(2, '0');
      const day = String(now.getDate()).padStart(2, '0');
      const todayWithSpecificTime = `${year}-${month}-${day} 23:59:59`;
      const conversions = await GetCryptoConversions(todayWithSpecificTime);
      setConversions(conversions);
    };
   
    fetchConversions();
  }, []); 

  useEffect(()=> {
    const findOldestDate = () =>{
      debugger;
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
      <p className = "converterInfoTitle">Конвертер криптовалют</p>
      <p className = "converterExtraInfoTitle">По курсу CoinCap</p>
      </div>
      <div className="container">
        <Converter isCrypto={true}/>
        <OptionalInfoPanel isCrypto={true}/>
      </div>
      <div className="info-container">
        <div className="info-icon">i</div>
        <div className="info-text">
            В конвертации используется среднерыночный курс. Данные предназначены только для информационных целей. Тариф имеет не соответсвия с фактическим.
        </div>
      </div>
      <div className="curranciesContainerInfo">
        <p className="conversionsInfoTitle">Текущие курсы криптовалют</p>
        <p className="conversionsInfoSubtitle">Данные предоставлены CoinCap.</p>
      </div>
    
      <div className="curranciesContainer">
        <div className="curranciesCryptoTable-Header">
          <div className="tableCryptoHeaderItem">Название</div>
          <div className="tableCryptoHeaderItem">Символ</div>
          <div className="tableCryptoHeaderItem">Цена</div>
          <div className="tableCryptoHeaderItem">Динамика</div>
        </div>
      <div className="curranciesTable">
        {conversions.map((group: ExchangeCryptoRateModel) => { 
          const imagePath = `/static/${group.baseCurrancyName}.png`;
          return (
            <div key={group.baseCurrancyName} className="tableCryptoRow">
              <div className="tableCryptoItem">
              <span className="baseCryptoCurrencyIcon">
               <img src={imagePath} className="cryptoCurrencyIcon" />
              </span>
                <span className="baseCryptoCurrencyName">
                  {group.baseCurrancyName}
                </span>
                <span className="currencyCryptoValue Symbol">
                {group.symbol}
              </span>
              <span className="currencyCryptoValue Rate">
                {group.rate.toFixed(2) + "$"}
              </span>
              <span className= {`currencyCryptoValue Difference ${group.difference.startsWith('+') ? 'text-green' : group.difference.startsWith('-') ? 'text-red' : ''}`}>
                  {group.difference}
              </span>
              </div>
            </div>
          );
        })}
      </div>
      <div className="scheduleContainerDate">
        <p className="exchangeDate">Курсы криптовалют по состоянию на {oldestDate}</p>
      </div>
      <div className="scheduleContainerInfo">
        <p className="scheduleInfoTitle">График изменения криптовалют</p>
        <p className="scheduleInfoSubtitle">Анализируйте историю изменений криптовалют, чтобы понимать, как различные экономические явления влияют на ваши финансовые операции.</p>
      </div>
      <div className='scheduleContainer'>
        <Chart isCrypto={true}/>
      </div>
      <div className='footer'>
        <p className='footerTitle'>© 2024 Конвертер валют </p>
      </div>
      </div>
    </div>
  );
}
