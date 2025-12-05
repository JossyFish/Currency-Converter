'use client';
import  '../currency.css';

export default function Info() {
    return (
        <div>
            <div className="containerInfo-Header">
                <p className = "converterInfoTitle">Информация о приложении</p>
                <p className = "converterExtraInfoTitle">Узнайте больше о нашем приложении для работы с курсами валют</p>
            </div>
            <div className="currencyData-container">
                <div className='info-appInfo'>
                    <div className='info-appInfo-header'>
                        <p className='info-InfoTitle'>О приложении</p>
                        <p className='info-ExtraInfoTitle'>Для чего создано приложение</p>
                    </div>
                    <div className='info-appInfo-container'>
                        <p className='info-appInfo-text'>Приложение предлагает актуальные курсы валют, собранные из надежных источников. 
                           Данные могут быть использованы для личных целей, разработки приложений или финансовой аналитики. 
                           Цель заключается в упрощении процесса получения информации и обеспечении удобства для всех пользователей.</p>
                    </div>
                </div>

                <div className='info-sources'>
                    <div className='info-appInfo-header'>
                            <p className='info-InfoTitle'>Источники</p>
                            <p className='info-ExtraInfoTitle'>Откуда берутся данные</p>
                        </div>
                        <div className='info-sources-container'>
                            <p>Альфа банк: <span className='link'>https://developerhub.alfabank.by/partner/public/rates</span></p>
                            <p>CoinCap: <span className='link'>https://api.coincap.io/v2/assets</span></p>
                            <p>НЦ РБ: <span className='link'>https://api.nbrb.by/exrates/rates</span></p>
                            <p>FreeCurrency API: <span className='link'>https://api.freecurrencyapi.com/v1/latest</span></p>
                        </div>
                </div>
            </div>
            <div className='footer-currrencyData'>
                <p className='footerTitle'>© 2024 Конвертер валют </p>
            </div>
        </div>
    );
}