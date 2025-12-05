'use client';
import { ApiData } from "../Components/ApiData";
import  '../currency.css';

export default function Currencydata() {
    return (
        <div>
            <div className="containerInfo-Header">
                <p className = "converterInfoTitle">Данные валют</p>
                <p className = "converterExtraInfoTitle">По курсу Национального банка Республики Беларусь и CoinCap</p>
            </div>
            <div className="currencyData-container">
                <ApiData/>
            </div>
            <div className='footer-currrencyData'>
                <p className='footerTitle'>© 2024 Конвертер валют </p>
            </div>
        </div>
    );
}