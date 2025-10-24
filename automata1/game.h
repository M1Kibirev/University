#ifndef GAME_H
#define GAME_H

#include <QTimer>

#include "visualizator.h"
#include "projector.h"
#include "carrotField.h"
#include "bunny.h"

class Game : public QObject
{
    Q_OBJECT
private:
    /// Кролик Джек
    Bunny* Jack;
    /// Морковное поле Оранж-Хэйвен
    CarrotField* OrangeHaven;

    /// Ограничения игрового поля
    unsigned SizeXLimit;
    unsigned SizeYLimit;

    /// Данные об игровом поле
    QVector<QVector<unsigned>> gameData;

    /// Таймер обновления поля
    QTimer m_timer;

    /// Флаг выполнеия
    QAtomicInt isRunning = false;

    /// Вернуть игровые данные
    QVector<QVector<unsigned>> getGameData() {
        return gameData;
    }

    /// Составить игровые данные
    void setGameData() {
        for (auto i = 0; i < gameData.size(); i++) {
            for (auto j = 0; j < gameData[i].size(); j++) {
                switch (OrangeHaven->GetWhatIsThat(i, j)) {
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
                case 4:
                    gameData[i][j] = 4;
                    break;
                }
            }
        }

        gameData[Jack->GetPosition().x()][Jack->GetPosition().y()] = 5;
    }

    /// Вернуть масштабирование игрового поля
    unsigned getScale() {
        return OrangeHaven->getScale();
    }

    void UpdateCarrotField() {
        Jack->Move(OrangeHaven);

        // Обновление морковочек
        if (cursorLeftButtonClicked)
            OrangeHaven->SetCarrot(cursorPosition.x(), cursorPosition.y());

        // Обновление кустичков
        if (cursorRightButtonClicked)
            OrangeHaven->SetShrub(cursorPosition.x(), cursorPosition.y());

        // Обновление курсорчика
        if (cursorIsMoved)
            OrangeHaven->SetCursor(cursorPosition.x(), cursorPosition.y());

        // Кнопочки не нажаты (((
        cursorRightButtonClicked = false;
        cursorLeftButtonClicked = false;
        cursorIsMoved = false;

        setGameData();
        gameVisualizator->Convert(gameData);
    }

    bool cursorRightButtonClicked = false;
    bool cursorLeftButtonClicked = false;
    bool cursorIsMoved = false;

    QPoint cursorPosition;

public:

    /// Игровой визуализатор
    Visualizator* gameVisualizator;

    Game(unsigned pixPosX, unsigned pixPosY, unsigned pixSizeX, unsigned pixSizeY, QPoint holePos, Projector* prj) {
        OrangeHaven = new CarrotField(pixSizeX, pixSizeY, holePos);

        Jack = new Bunny(pixPosX / OrangeHaven->getScale(), pixPosY / OrangeHaven->getScale(),
                         pixSizeX / OrangeHaven->getScale(), pixSizeY / OrangeHaven->getScale(), holePos);

        SizeXLimit = pixSizeX / OrangeHaven->getScale();
        SizeYLimit = pixSizeY / OrangeHaven->getScale();

        gameVisualizator = new Visualizator(prj);

        unsigned xReserveSize = pixSizeX / OrangeHaven->getScale();
        unsigned yReserveSize = pixSizeY / OrangeHaven->getScale();

        gameData.reserve(xReserveSize);

        for (unsigned i = 0; i < xReserveSize; ++i) {
            QVector<unsigned> innerVector;
            innerVector.reserve(yReserveSize);
            for (unsigned j = 0; j < yReserveSize; ++j) {
                innerVector.append(4);
            }
            gameData.append(innerVector);
        }

    }

    void Start()
    {
        connect(&m_timer, &QTimer::timeout, [this](){
            UpdateCarrotField();
            m_timer.start();
        });

        m_timer.setInterval(100);
        m_timer.start();
    }

    void Stop()
    {
        m_timer.stop();
    }

    /// Курсорчик подвигали
    void cursorMoved(const QPoint& pos) {
        cursorIsMoved = true;
        cursorPosition = pos;
    }

    /// Правую кнопочку нажали
    void rightButtonClicked() {
        cursorRightButtonClicked = true;
    }

    /// Левую кнопочку нажали
    void leftButtonClicked() {
        cursorLeftButtonClicked = true;
    }
};

#endif // GAME_H
