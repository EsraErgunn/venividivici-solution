

int x=0;
while( x<=100){
    string cikti = "";
 while(x % 3 == 0 && x % 5 == 0 && x % 9 == 0){
     cikti = "VeniVidiVici";
         break;
 };
 while (x % 3 == 0 && x % 5 == 0 && cikti == " ") {
         cikti = "VeniVidi";
         break;
     };
 while(x % 3 == 0 && cikti == ""){
        cikti="Veni";
        break;
    };    
    Console.WriteLine(x+":"+cikti);
    x++;
};

/*
string[] kelimeler = {" " , "veni" , "venividi" , "venividivici"};

for(int y = 1; y <= 100; y++){

    int a =(y%3==0)? 1:0;
    int b =(y % 5 == 0) ? 1:0;
    int c = (y % 9 == 0) ? 1:0;

    int kontrol = a + b + c;

    Console.WriteLine(y+ ":"+ kelimeler[kontrol]);
}

*/