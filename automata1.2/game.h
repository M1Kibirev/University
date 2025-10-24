#ifndef GAME_H
#define GAME_H

#include "bunny.h"
#include "carrotField.h"
#include "visualizator.h"
#include "projector.h"

#include <QTimer>

class Game : public QObject
{
    Q_OBJECT
private:
    const unsigned FIELD_SCALE = 20;

    /// Кролик
    Bunny *Jack;
    /// Морковное поле
    CarrotField *OrangeHaven;

    /// Данные об игре
    QVector<QVector<unsigned>> gameData;
    /// Таймер игры
    QTimer timer;

public:
    Visualizator* gameVisualizator;

    Game(QPoint pos, QPoint max, Projector* prj) {
        //qDebug() << "Game.Game!";
        OrangeHaven = new CarrotField(pos, max);
        Jack = new Bunny(pos, OrangeHaven, max);
        gameVisualizator = new Visualizator(prj);

        unsigned resX = max.x() / FIELD_SCALE;
        unsigned resY = max.y() / FIELD_SCALE;

        //qDebug() << "resX = " << resX;
        //qDebug() << "resY = " << resY;

        gameData.reserve(resX);

        for (unsigned i = 0; i < resX; ++i) {
            QVector<unsigned> innerVector;
            innerVector.reserve(resY);
            for (unsigned j = 0; j < resY; ++j) {
                innerVector.append(3);
            }
            gameData.append(innerVector);
        }
    }

    QVector<QVector<unsigned>> getGameData() {
        //qDebug() << "Game.getGameData!";
        return gameData;
    }

    void setGameData() {
        //qDebug() << "Game.setGameData!";
        for (auto i = 0; i < gameData.size(); i++) {
            for (auto j = 0; j < gameData[i].size(); j++) {
                switch (OrangeHaven->getValue(QPoint(i, j))) {
                case 0:
                    gameData[i][j] = 0;
                    break;
                case 1:
                    gameData[i][j] = 1;
                    break;
                case 2:
                    gameData[i][j] = 2;
                    break;
                case 3:
                    gameData[i][j] = 3;
                    break;
                }
            }
        }

        qDebug() << gameData.size();
        gameData[Jack->getPosition().x()][Jack->getPosition().y()] = 4;
    }

    void Start()
    {
        //qDebug() << "Game.Start!";
        connect(&timer, &QTimer::timeout, [this](){
            Jack->update();
            setGameData();
            gameVisualizator->Convert(gameData);
            timer.start();
        });

        timer.setInterval(100);
        timer.start();
    }

    void Stop()
    {
        //qDebug() << "Game.Stop!";
        timer.stop();
    }

    void cursorMoved(QPoint pos) {
        //qDebug() << "Game.cursorMoved!" << pos;
        //qDebug() << "Game.getCursor! Before = " << OrangeHaven->getCursor();
        OrangeHaven->setCursor(pos);
        //qDebug() << "Game.getCursor! After = " << OrangeHaven->getCursor();
    }

    void leftButtonClicked() {
        //qDebug() << "Game.leftButtonClicked!" << OrangeHaven->getCursor();
        OrangeHaven->setCarrot(OrangeHaven->getCursor());
    }
};

#endif // GAME_H
