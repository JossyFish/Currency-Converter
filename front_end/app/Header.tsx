import Link from 'next/link';
import "./currency.css"; 

export const Header = () => {
  return (
    <header className="Header">
      <nav className="Header-Nav">
        <ul>
          <li>
            <Link href="/">Валюта</Link>
          </li>
          <li>
            <Link href="/crypto">Криптовалюта</Link>
          </li>
          <li>
            <Link href="/currencydata">Данные валют</Link>
          </li>
          <li>
            <Link href="/info">Еще</Link>
          </li>
        </ul>
      </nav>
    </header>
  );
};