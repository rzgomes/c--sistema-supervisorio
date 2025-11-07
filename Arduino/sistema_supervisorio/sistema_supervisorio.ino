const int pinoLDR = A0;
const int pinoLED = 7;

void setup() {
  Serial.begin(9600);
  
  pinMode(pinoLED, OUTPUT);
  
  digitalWrite(pinoLED, LOW);
}

void loop() {
  int valorLDR = analogRead(pinoLDR);
  
  Serial.println(valorLDR);
  
  if (Serial.available() > 0) {
    char comando = Serial.read();
    
    if (comando == '1') {
      digitalWrite(pinoLED, HIGH); 
    } 
    else if (comando == '0') {
      digitalWrite(pinoLED, LOW); 
    }
  }
  
  delay(500);
}