#ifndef ALPHABET_H
#define ALPHABET_H

#include <vector>
#include <string>

#include <QDebug>

class Alphabet
{
private:
    std::vector<QChar> alphabet;  // Используем QChar вместо wchar_t

public:
    Alphabet() {}

    void clear() {
        alphabet.clear();
    }

    void add(const std::vector<QChar>& add) {
        qDebug() << "add";
        alphabet.insert(alphabet.begin(), add.begin(), add.end());
    }

    int indexOf(const QChar& ch) const {
        auto it = std::find(alphabet.begin(), alphabet.end(), ch);
        if (it != alphabet.end()) {
            return std::distance(alphabet.begin(), it);
        }
        return -1;
    }

    std::vector<QChar> get() const {
        return alphabet;
    }

    void rotate(int s) {
        std::rotate(alphabet.begin(), alphabet.begin() + s, alphabet.end());
    }

    size_t size() const {
        return alphabet.size();
    }
};

#endif // ALPHABET_H
