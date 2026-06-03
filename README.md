# Alphalindrome

**Alphalindrome** is an interactive Pushdown Automaton (PDA) simulator built for the Informatics Automata Practicum. It is designed to automatically determine whether an alphanumeric string is a member of the specific context-free language $L = \{ w \in \Sigma^* \mid w = w^R \}$, where the alphabet is defined as $\Sigma = \{a, ..., z\} \cup \{0, ..., 9\}$.

---

## Key Features

- **Two-Pointer Validation**: Instantly evaluates strings using a highly optimized algorithm, achieving $O(N)$ time complexity and $O(1)$ space complexity without the need for a literal static memory stack.
- **Strict Pre-processing**: Accurately filters the input by natively ignoring symbols, whitespaces, and letter cases to strictly comply with the `(letter + digit)*` input constraint.
- **Native Transparency**: Integrates the Windows Desktop Window Manager (DWM) API to inject immersive Mica/Acrylic transparency effects natively into the application.
- **Modern UI/UX**: Features a custom-built, Next.js-inspired glassmorphism interface with real-time Light/Dark mode detection that seamlessly synchronizes with Windows OS system preferences.

## Tech Stack

- **Language**: C# (.NET 8)
- **Framework**: Windows Presentation Foundation (WPF)
- **Logic**: Optimized Two-Pointer deterministic string validation algorithm.

## Installation

1. Go to the [Releases](https://github.com/devreonid/Alphalindrome/releases/) page.
2. Download `Alphalindrome_v1.0.0.exe`.
3. Run the installer and run the executable directly. No additional .NET runtime installation is required!

## Contributors (Automata Team 14)

This project was engineered by **Automata Team 14 Informatics ITS**:
- **Raziq Danish Safaraz**
- **Danish Faiq Ibad Yuadi**
- **Rafa Huga Nirando**

## Academic Affiliation

**Department of Informatics**
**Institut Teknologi Sepuluh Nopember (ITS)**
*Surabaya, Indonesia*

## License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

---
*Developed for Informatics Automata Practicum 2026.*