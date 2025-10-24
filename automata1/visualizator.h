#ifndef VISUALIZATOR_H
#define VISUALIZATOR_H

#include <QObject>
#include <QPixmap>
#include <QPainter>
#include <QVector>
#include <QColor>

#include "projector.h"

// Определяем цвета для игровых объектов
const QColor COLOR_CARROT(255, 165, 0);   // Оранжевый для морковки
const QColor COLOR_BUSH(0, 100, 0);       // Тёмно-зелёный для куста
const QColor COLOR_CURSOR(50, 200, 50); // Светло-зелёный для курсора
const QColor COLOR_GRASS(50, 200, 50);  // Светло-зелёный для травы
const QColor COLOR_RABBIT(255, 255, 255); // Белый для кролика
const QColor COLOR_HOLE(128, 64, 48); // Коричневый для норы

class Visualizator : public QObject
{
    Q_OBJECT
private:
    // Определяем размеры квадратиков и общего изображения
    const int TILE_SIZE = 20;
    const int IMAGE_SIZE = 521;

    Projector* gameObserver;

public:
    Visualizator(Projector* obs) : gameObserver(obs) {}

    void Convert(QVector<QVector<unsigned>> gameData) {
        QPixmap pixmap(IMAGE_SIZE, IMAGE_SIZE);
        pixmap.fill(Qt::black); // Заполняем фоновый цвет

        QPainter painter(&pixmap);

        for (int x = 0; x < gameData.size(); x++) {
            for (int y = 0; y < gameData[x].size(); y++) {
                unsigned value = gameData[x][y];
                QColor color;

                switch (value) {
                case 0:
                    color = COLOR_CARROT;
                    break;
                case 1:
                    color = COLOR_BUSH;
                    break;
                case 2:
                    color = COLOR_CURSOR;
                    break;
                case 3:
                    color = COLOR_HOLE;
                    break;
                case 4:
                    color = COLOR_GRASS;
                    break;
                case 5:
                    color = COLOR_RABBIT;
                    break;
                default:
                    color = Qt::black;
                }

                painter.fillRect(x * TILE_SIZE + 1, y * TILE_SIZE + 1, TILE_SIZE - 1, TILE_SIZE - 1, color);
            }
        }

        emit PrintToWindow(pixmap);
    }

signals:
    void PrintToWindow(QPixmap pixmap);
};

#endif // VISUALIZATOR_H
