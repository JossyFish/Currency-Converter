import { useState, useEffect} from 'react';
import {GetJsonFile} from '../Middlewares/currency'

export const ApiData = () => {
    const [url, setUrl] = useState<string>("");
    const [notification, setNotification] = useState<string | null>(null);
    const [date, setDate] = useState<string>("");

     useEffect(() => {
        const fetchUrl = async () => {
            const now = new Date();
            const year = now.getFullYear();
            const month = String(now.getMonth() + 1).padStart(2, '0');
            const day = String(now.getDate()).padStart(2, '0');
            const todayWithSpecificTime = `${year}-${month}-${day} 23:59:59`;
            setDate(todayWithSpecificTime);

            setUrl(`https://localhost:7217/api/Currencies/getDataJson?date=${todayWithSpecificTime}`);
        };
       
        fetchUrl();
      }, []); 

      const copyFile = async () =>
      {
        await navigator.clipboard.writeText(url);
        setNotification('URL скопирован в буфер обмена');
        setTimeout(() => setNotification(null), 2000);
      };

      const downloadData = async () =>{
        const jsonData = await GetJsonFile(date);

        if (jsonData) {
          const blob = new Blob([JSON.stringify(jsonData, null, 2)], { type: 'application/json' });

          const url = URL.createObjectURL(blob);
          
          const a = document.createElement('a');
          a.href = url;
          a.download = `exchangeRate_${date}.json`; 
          document.body.appendChild(a);
          
          a.click();
          
          document.body.removeChild(a);
          
          URL.revokeObjectURL(url);
        } else {
          console.error('Ошибка при получении данных');
        }
      };

    return ( 
        <div className='api-data'>
             {notification && (
                    <div className="notification">
                        {notification}
                    </div>
                )}
            <div className='apiData-header'>
                <p className='apiData-InfoTitle'>Актуальные данные о курсах валют</p>
                <p className='apiData-ExtraInfoTitle'>Получите актуальные данные о курсах валют для интеграции в ваши проекты или работы.</p>
            </div>
            <div className='apiData-container'>
                <p className='apiData-placeholderTitle'>URL для скачивания данных</p>
                <div className='apiData-input-container'>
                <input
                    type="number"
                    className='apiData-ApiHolder'
                    value={url}
                    readOnly
                    placeholder={url}
                    step="0.01"
                />
                 <button className='apiData-button' onClick={copyFile}>
                    <img src="/static/copy.png" alt="Close" style={{ width: '25px', height: '25px'}} />
                </button>
                </div>
            </div>
           <div className='apiData-footer'>
                    <p className='apiData-extraTitle'>
                        Вы можете скачать актуальные данные курсов валют, которые обновляются в режиме реального времени.<br />
                        Эти данные подходят для использования в аналитике, разработке финансовых приложений, а также для<br />
                        мониторинга изменений на валютном рынке.
                    </p>
                    <button className='apiData-downloadButton' onClick={downloadData}>
                    Скачать файл
                </button>
           </div>
        </div>
     );
};