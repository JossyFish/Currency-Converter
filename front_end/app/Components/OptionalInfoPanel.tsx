import React, { useState, useEffect } from 'react';
import {GetAlfaConversions,GetPopularConversions} from "../Middlewares/currency"
import { ConversionModel } from '../Models/ConversionModel';


interface OptionalInfoPanelProps {
    isCrypto: boolean;
  }

export const OptionalInfoPanel = ({isCrypto}:OptionalInfoPanelProps) => {
    const [conversions, setConversions] = useState<ConversionModel[]>([]);

    useEffect(() => {
        const fetchConversions = async () => {
            let values: ConversionModel[];
            if(isCrypto){
                values = await GetPopularConversions();
            }
            else{
                values = await GetAlfaConversions();
            }
            setConversions(values);
        };

        fetchConversions();
    }, []);


    return (
        <div className="optionalInfoPanel">
            <div className='optionalInfoPanel-header'>
                <p className='optionalInfoPanel-InfoTitle'> {isCrypto ? 'Популярные монеты' : 'Актуальный А-курс'}</p>
                <p className='optionalInfoPanel-ExtraInfoTitle'>{isCrypto ? 'По курсу CoinCap' : 'По курсу Альфабанка'}</p>
            </div>
            <div className={`optionalInfoTable-Header ${isCrypto ? 'crypto-header' : ''}`}>
                <div className="optionalInfoPanelHeaderItem">{isCrypto ? 'Монета' : 'Валюта'}</div>
                <div className="optionalInfoPanelHeaderItem">{isCrypto ? 'Цена' : 'Продать'}</div>
                <div className="optionalInfoPanelHeaderItem">{isCrypto ? 'Динамика' : 'Купить'}</div>
            </div>
            <ul className="baseCurrencyList">
            {conversions.map((group: ConversionModel, index) => {
                const imagePath = isCrypto ?  `/static/${group.startCurrencyName}.png` : `/static/${group.targetCurrencyName}.png`;
                return (
                    <li key={index}>
                        <span className="alfaConversionNameRate">
                        <img src={imagePath} className="baseCurrencyIcon" />
                        {isCrypto ? group.startCurrencyName : group.targetCurrencyName}
                        </span>
                        <span className="alfaConversionSellRate">
                        {isCrypto ? group.rate.toFixed(2) + "$" : group.rate.toFixed(2)}
                        </span>
                        <span className={`alfaConversionBuyRate ${isCrypto ? (group.buyRate != null && group.buyRate > 0 ? 'text-green' : group.buyRate != null && group.buyRate < 0 ? 'text-red' : '') : ""}`}>
                        {isCrypto ? (group.buyRate != null ? (group.buyRate > 0 ? '+' + group.buyRate.toFixed(2) + '%' : group.buyRate.toFixed(2) + '%') : '-') : (group.buyRate != null ? group.buyRate.toFixed(2) : '-')}
                        </span>
                    </li>
                );
            })}
        </ul>
        </div>
    );
};