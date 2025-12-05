import React, { useState, useEffect } from 'react';
import {GetGraphPoints, GetCurrencies,  GetCryptoCurrencies} from "../Middlewares/currency"
import { GraphPoints } from '../Models/GraphPoints';
import { Line } from 'react-chartjs-2';
import { Chart as ChartJS, LineElement, CategoryScale, LinearScale, PointElement } from 'chart.js';
import { CurrencyRatio } from '../Models/CurrencyRatio';

ChartJS.register(LineElement, CategoryScale, LinearScale, PointElement);

interface ChartProps {
    isCrypto: boolean;
  }


export const Chart = ({isCrypto}:ChartProps) => {
    const [currencies, setCurrencies] = useState<string[]>([]);
    const [points, setPoints] = useState<GraphPoints|null>(null);
    const [relativeCurrency, setRelativeCurrency] = useState<string>("");
    const [targetCurrency, setTargetCurrency] = useState<string>(""); 

    useEffect(() => {
        const fetchCurrencies = async () => {
            let values: string[];
            if(isCrypto){
                values = await GetCryptoCurrencies();
                setTargetCurrency("USD");
                setRelativeCurrency(values[0]);
            }else{
            values = await GetCurrencies();
            const relativeIndex = values.indexOf("USD");
            const targetIndex = values.indexOf("BYN");
            if (targetIndex !== -1) {
                setTargetCurrency(values[targetIndex]);
            }
            if (relativeIndex !== -1) {
                setRelativeCurrency(values[relativeIndex]);
            }
            }
            setCurrencies(values);
            };
           
        fetchCurrencies();
    }, []);

    const getChartData = () => {
        if (!points) return { labels: [], datasets: [] };

        const labels = Object.keys(points.points); 
        const data = Object.values(points.points); 

        return {
            labels,
            datasets: [
                {
                    label: `${points.relativeCurrencyName} to ${points.targetCurrencyName}`,
                    data,
                    borderColor: 'rgb(56, 44, 150)',
                    backgroundColor: 'rgba(75, 192, 192, 0.2)',
                    fill: true,
                },
            ],
        };
    };

    useEffect(() => {
        const handleSelectChange = async () => {
            if (relativeCurrency !== targetCurrency) {
                let values = await GetGraphPoints(targetCurrency, relativeCurrency);
                
                if (CurrencyRatio[relativeCurrency] && values) {
                    values.points = Object.fromEntries(
                        Object.entries(values.points).map(([key, value]) => [key, value * CurrencyRatio[relativeCurrency]])
                    );
                }
                setPoints(values);
            }
        };
        
        handleSelectChange();
    }, [relativeCurrency, targetCurrency]);


    return (
        <div className='ChartPanel'>
            <div className="ChartData">
                {points && (
                    <Line data={getChartData()} />
                )}
            </div>
            <div className='ChartSelectors'>
            <select value={targetCurrency} className='chart-TargetSelect' onChange={(e) => setTargetCurrency(e.target.value)}>
                {isCrypto ? (
                    <option value="USD">USD</option>
                    ) : (
                    currencies.map((currency) => (
                        <option key={currency} value={currency}>
                            {currency}
                        </option>
                    ))
                )}
            </select>
            <select value={relativeCurrency}  className='chart-RelativeSelect' onChange={(e) => setRelativeCurrency(e.target.value)}>
                {currencies.map((currency) => (
                    <option key={currency} value={currency}>
                        {currency}
                    </option>
                ))}
            </select>
            </div>
        </div>
    );
};