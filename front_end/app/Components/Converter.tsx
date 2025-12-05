import React, { useState, useEffect } from 'react';
import {GetCurrencies, GetCryptoCurrencies, Convert} from "../Middlewares/currency"

interface ConverterProps {
    isCrypto: boolean;
  }

export const Converter = ({isCrypto}:ConverterProps) => {
    const [currencies, setCurrencies] = useState<string[]>([]);
    const [initialCurrency, setInitialCurrency] = useState<string>("");
    const [targetCurrency, setTargetCurrency] = useState<string>(""); 
    const [amount, setAmount] = useState('0.00');
    const [result, setResult] = useState('0.00');
    const [date, setDate] = useState('');
    const MAX_LENGTH = 15;


  useEffect(() => {
    const fetchCurrencies = async () => {
      let values: string[];
      if(isCrypto){
        values = await GetCryptoCurrencies();
        values.unshift('USD');
      }else{
        values = await GetCurrencies();
     }
      setCurrencies(values);
      if (values.length > 1) {
        setInitialCurrency(values[0]); 
        setTargetCurrency(values[1]); 
    }
    };
    const defineDate = async () => {
    const today = new Date();
    const formattedDate = today.toISOString().split('T')[0];
    setDate(formattedDate);
    }
    fetchCurrencies();
    defineDate();
  }, []); 

  useEffect(()=>{
    const fetchResult = async () => {
        if(initialCurrency != targetCurrency){
        const result = await Convert(initialCurrency,targetCurrency,Number(amount),date);
        if(isCrypto)
        {
            setResult(result.toFixed(3));
        }
        else{
        setResult(result.toFixed(2));}
        }
        else{
            setResult(amount);
        }
      };
      fetchResult();
  }, [initialCurrency,targetCurrency])

    const handleAmountChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
        let value = e.target.value;
        value = value.replace(',', '.'); 
        value = value.replace(/\.(\.)*/g, '.');

        if (value.length > MAX_LENGTH) {
            return; 
        }
    
        if (isNaN(parseFloat(value))) {
            setAmount('');
            setResult('');
        } else {
            setAmount(value);
            if(initialCurrency != targetCurrency){
            const result = await Convert(initialCurrency,targetCurrency,Number(value),date);
                if(isCrypto)
                {
                    setResult(result.toFixed(3));
                }
                else{
                setResult(result.toFixed(2));}
            }
            else{
                setResult(value);
            }
        }
    };

    const changeSelectsValues = async () =>{
        var tempInitialCurrency = initialCurrency;
        setInitialCurrency(targetCurrency);
        setTargetCurrency(tempInitialCurrency);
    };


    return (
        <div className="currency-converter">
            <div className='currencyConverter-header'>
                <p className = "currencyConverter-InfoTitle">Конвертер валют</p>
                <p className = "currencyConverter-ExtraInfoTitle">Для конвертации введите сумму и выберите валюту</p>
            </div>
            <div className="currencyConverter-selects">
            <select value={initialCurrency} className='currencyConverter-InitialSelect' onChange={(e) => setInitialCurrency(e.target.value)}>
                {currencies.map((currency) => (
                    <option key={currency} value={currency}>
                        {currency}
                    </option>
                ))}
            </select>
            <button className='currencyConverter-changeSelectsValues' onClick={changeSelectsValues}>
             <img src='/static/changeSelects.svg' className="changeSelects-image" style = {{ height: '20px', width: '20px'}}  />
            </button>
            <select value={targetCurrency}  className='currencyConverter-TargetSelect' onChange={(e) => setTargetCurrency(e.target.value)}>
                {currencies.map((currency) => (
                    <option key={currency} value={currency}>
                        {currency}
                    </option>
                ))}
            </select>
            </div>
            <div className="currencyConverter-inputs">
            <input
                type="number"
                className='currencyConverter-InitialInput'
                value={amount}
                onChange={handleAmountChange}
                placeholder="Введите сумму"
                step="0.01"
            />

            <input
                type="number"
                className='currencyConverter-TargetInput'
                value={result}
                readOnly
                placeholder="Результат"
                step="0.01"
            />
            </div>

        </div>
    );
};
