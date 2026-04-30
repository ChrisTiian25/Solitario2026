<div align="center">

# 🃏 Solitario Klondike 2026

**Applicazione desktop Windows — WPF / C# / .NET 10**





</div>

---

## 📖 Descrizione

Implementazione del classico **Solitario Klondike** per Windows, sviluppata come progetto individuale in C# con framework **WPF (Windows Presentation Foundation)** e architettura **MVVM**.

L'obiettivo del gioco è spostare tutte le 52 carte sulle quattro pile fondazione (una per ogni seme ♥ ♦ ♣ ♠), costruendole in ordine crescente dall'Asso al Re.

---

## ✨ Funzionalità

| Funzionalità | Descrizione |
|---|---|
| 🖱️ **Drag & Drop** | Sposta le carte trascinandole con il mouse |
| ↩️ **Annulla mossa** | Torna indietro di una mossa (`Ctrl+Z`) |
| 🔁 **Riavvia partita** | Ricomincia con lo stesso mazzo |
| 🆕 **Nuova partita** | Genera un nuovo mazzo casuale (`Ctrl+N`) |
| 🤖 **Auto-Solve** | Risoluzione automatica animata del finale |
| ⏱️ **Cronometro** | Timer e contatore mosse in tempo reale |
| 🎨 **Retro carta** | Scegli tra retro blu o rosso |
| 🎉 **Schermata vittoria** | Animazione coriandoli al completamento |
| 💫 **Splash screen** | Schermata di avvio animata |

---

## 🚀 Come giocare

### Scarica ed esegui
1. Vai nella sezione [**Releases**](../../releases/latest)
2. Scarica il file `Solitario2026.zip`
3. Estrai la cartella
4. Lancia `Solitario2026.exe`

> ✅ Nessuna installazione richiesta. Il runtime .NET è incluso nel pacchetto.
> ⚠️ Richiede Windows 10 (1903) o superiore, 64-bit.

### Regole del gioco
- **Tableau**: 7 colonne — le carte si impilano in ordine decrescente, alternando rosso e nero
- **Stock**: clicca per pescare una carta alla volta
- **Fondazioni**: costruisci dall'Asso al Re per ogni seme
- Una colonna vuota accetta solo un **Re**

### Scorciatoie da tastiera
| Tasto | Azione |
|---|---|
| `Ctrl+N` | Nuova partita |
| `Ctrl+Z` | Annulla ultima mossa |

---

## 🏗️ Architettura del progetto

```
Solitario2026/
├── Models/
│   ├── Card.cs          # Modello carta (IsFaceUp, ImagePath, Seme, Valore)
│   ├── Deck.cs          # Mazzo con shuffle Fisher-Yates
│   └── Enum.cs          # Enum Seme e Valore
├── ViewModels/
│   ├── MainViewModel.cs # Logica di gioco, mosse, undo, auto-solve
│   └── RelayCommand.cs  # Implementazione ICommand per MVVM
├── Views/
│   ├── MainWindow.xaml  # Interfaccia principale, drag & drop
│   ├── SplashScreen.xaml
│   └── VictoryWindow.xaml
└── Images/              # 52 carte + retri
```

**Pattern architetturale:** MVVM (Model-View-ViewModel)  
**Binding:** `ObservableCollection<Card>` + `INotifyPropertyChanged`  
**Comandi:** `RelayCommand` / `RelayCommand<T>`

---

## 🛠️ Sviluppo — Come aprire il progetto

### Requisiti
- Visual Studio 2022 (o superiore)
- .NET 10 SDK
- Windows 10/11

### Avvio
```bash
git clone https://github.com/TUO-USERNAME/Solitario2026.git
cd Solitario2026
# Apri Solitario2026.sln in Visual Studio
# Premi F5 per avviare
```

---

## 🧠 Dettagli tecnici salienti

- **Shuffle**: algoritmo Fisher-Yates — O(n), distribuzione uniforme
- **Undo**: pattern Memento — snapshot immutabile dell'intero stato di gioco
- **Auto-Solve**: DispatcherTimer (175ms/tick) che risolve automaticamente il finale
- **Cambio retro**: evento globale `CardBackProvider.BackChanged` — aggiorna tutti i binding istantaneamente
- **Coriandoli**: generazione dinamica di `Rectangle`/`Ellipse` su Canvas con tre `DoubleAnimation` parallele

---

## 📚 Tecnologie utilizzate

- **C# 13** con Nullable Reference Types
- **WPF** (Windows Presentation Foundation) — rendering DirectX
- **.NET 10** (Windows)
- **XAML** per la definizione dell'interfaccia
- **MVVM** come pattern architetturale

---

<div align="center">

**Christian Scarpa — 4C Informatica**  
Anno scolastico 2025/2026

</div>
