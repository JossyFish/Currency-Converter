import { Layout } from "antd";
import {Header} from "./Header";

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (  
    <html lang="en">
      <body>
        <Header />
        {children}
      </body>
    </html>
  );
}
