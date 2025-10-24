#ifndef ENCODER_H
#define ENCODER_H

#include <string>
#include <algorithm>

#include <QDebug>

#include "alphabet.h"

class CIPD
{
private:
    Alphabet original;    // Алфавит
    Alphabet encrypted;  // Зашифрованный алфавит
    int shift;           // Сдвиг

    void transform()
    {
        qDebug() << "transform";
        encrypted = original;
        encrypted.rotate(shift);
        qDebug() << encrypted.get().at(0);
    }

public:
    CIPD() : shift(0) {}

    void setAlphabet(const Alphabet& alp) {
        qDebug() << "setAlphabet";
        original = alp;
        shift = 0;
    }

    void setShift(int s) {
        qDebug() << "setShift";
        if (s < static_cast<int>(original.size()))
            shift = s;
        
        transform();
    }

    QString encode(const QString& str) {
        qDebug() << "encode";
        qDebug() << str;

        QString bufStr;
        
        for (int i = 0; i < str.size(); i++) {
            QChar bufChar = str.at(i);
            int position = original.indexOf(bufChar);

            if (position != -1) {
                bufStr.append(encrypted.get().at(position));
            }
        }

        qDebug() << bufStr;
        return bufStr;
    }

    QString decode(const QString& str) {
        qDebug() << "decode";
        QString bufStr;

        for (int i = 0; i < str.size(); i++) {
            QChar bufChar = str.at(i);
            int position = encrypted.indexOf(bufChar);

            if (position != -1) {
                bufStr.append(original.get().at(position));
            }
        }

        qDebug() << bufStr;
        return bufStr;
    }
};

#endif // ENCODER_H
