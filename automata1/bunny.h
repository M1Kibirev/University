#ifndef BUNNYMOVEMENT_H
#define BUNNYMOVEMENT_H

#include <QPoint>
#include <QVector>
#include <QQueue>

#include "bunnyBrain.h"
#include "carrotField.h"

class Bunny
{
private:
    /// Максимальное количество посещаемых лужаек
    const unsigned MAX_VISITS = 100;
    /// Мозг кролика
    BunnyBrain Brain;
    /// Местоположение
    QPoint Position;
    /// Посещённые места
    //QQueue<QPoint> VisitedPlaces;
    /// Максимальное меcтоположение
    QPoint MaxPos;
    /// Местоположение норы
    QPoint Hole;

    enum class FieldSeekDirection {
        Up, Down, Left, Right
    };

    CarrotField::FieldType GetFieldType(CarrotField* carrotField, FieldSeekDirection sd) {
        QPoint seekPos;

        switch (sd) {
        case FieldSeekDirection::Down:
            seekPos.setX(Position.x());
            if (Position.y() != MaxPos.y())
                seekPos.setY(Position.y() + 1);
            else
                seekPos.setY(0);
            break;
        case FieldSeekDirection::Up:
            seekPos.setX(Position.x());
            if (Position.y() != 0)
                seekPos.setY(Position.y() - 1);
            else
                seekPos.setY(MaxPos.y());
            break;
        case FieldSeekDirection::Left:
            if (Position.x() != 0)
                seekPos.setX(Position.x() - 1);
            else
                seekPos.setX(MaxPos.x());
            seekPos.setY(Position.y());
            break;
        case FieldSeekDirection::Right:
            if (Position.x() != MaxPos.x())
                seekPos.setX(Position.x() + 1);
            else
                seekPos.setX(0);
            seekPos.setY(Position.y());
            break;
        }

        return carrotField->GetWhatIsThat(seekPos);
    }

    QPoint GetMove(FieldSeekDirection sd) {
        QPoint seekPos;

        switch (sd) {
        case FieldSeekDirection::Down:
            seekPos.setX(Position.x());
            if (Position.y() != MaxPos.y() - 1)
                seekPos.setY(Position.y() + 1);
            else
                seekPos.setY(0);
            break;
        case FieldSeekDirection::Up:
            seekPos.setX(Position.x());
            if (Position.y() != 0)
                seekPos.setY(Position.y() - 1);
            else
                seekPos.setY(MaxPos.y() - 1);
            break;
        case FieldSeekDirection::Left:
            if (Position.x() != 0)
                seekPos.setX(Position.x() - 1);
            else
                seekPos.setX(MaxPos.x() - 1);
            seekPos.setY(Position.y());
            break;
        case FieldSeekDirection::Right:
            if (Position.x() != MaxPos.x() - 1)
                seekPos.setX(Position.x() + 1);
            else
                seekPos.setX(0);
            seekPos.setY(Position.y());
            break;
        }

        return seekPos;
    }

    // Функция для вычисления расстояния между двумя точками
    double CalculateDistance(const QPoint& p1, const QPoint& p2) {
        return std::sqrt(std::pow(p1.x() - p2.x(), 2) + std::pow(p1.y() - p2.y(), 2));
    }

    QPoint FindClosestPoint(const QVector<FieldSeekDirection>& changePos, const QPoint& startPos) {
        QPoint closestPoint;
        double minDistance = std::numeric_limits<double>::max(); // Инициализируем максимальным значением

        for (const FieldSeekDirection& direction : changePos) {
            QPoint movePoint = GetMove(direction);
            double distance = CalculateDistance(startPos, movePoint);

            if (distance < minDistance) {
                minDistance = distance;
                closestPoint = movePoint;
            }
        }

        return closestPoint;
    }

public:
    Bunny(unsigned posX, unsigned posY, unsigned xLimit, unsigned yLimit, QPoint holePos) :
        Brain(), Position(posX, posY), MaxPos(xLimit, yLimit), Hole(holePos) {}
/*
    /// Посещал ли место
    bool isVisited(QPoint place) {
        return VisitedPlaces.contains(place);
    }
    /// Посетить место
    void setVisited(QPoint point) {
        if (VisitedPlaces.size() == MAX_VISITS)
            VisitedPlaces.dequeue();
        VisitedPlaces.enqueue(point);
    }
*/
    /// Двигать кролика
    void Move(CarrotField* carrotField) {
        QVector<FieldSeekDirection> changePos;

        bool carrotIsFinded = false;

        if (Brain.iAmIsActive()) {
            switch (GetFieldType(carrotField, FieldSeekDirection::Left)) {
                case CarrotField::FieldType::Carrot:
                    //setVisited(Position);
                    Position = GetMove(FieldSeekDirection::Left);
                    carrotField->SetCarrot(Position);
                    Brain.CarrotTaked();
                    carrotIsFinded = true;
                    break;
                case CarrotField::FieldType::Shrub:
                case CarrotField::FieldType::Cursor:
                case CarrotField::FieldType::Hole:
                    break;
                case CarrotField::FieldType::Grass:
                    //if (!isVisited(GetMove(FieldSeekDirection::Left)));
                        changePos.push_back(FieldSeekDirection::Left);
                    break;
            }

            if (!carrotIsFinded) {
                switch (GetFieldType(carrotField, FieldSeekDirection::Right)) {
                    case CarrotField::FieldType::Carrot:
                        //setVisited(Position);
                        Position = GetMove(FieldSeekDirection::Right);
                        carrotField->SetCarrot(Position);
                        Brain.CarrotTaked();
                        carrotIsFinded = true;
                        break;
                    case CarrotField::FieldType::Shrub:
                    case CarrotField::FieldType::Cursor:
                    case CarrotField::FieldType::Hole:
                        break;
                    case CarrotField::FieldType::Grass:
                        //if (!isVisited(GetMove(FieldSeekDirection::Right)));
                            changePos.push_back(FieldSeekDirection::Right);
                        break;
                }
            }

            if (!carrotIsFinded) {
                switch (GetFieldType(carrotField, FieldSeekDirection::Up)) {
                    case CarrotField::FieldType::Carrot:
                        //setVisited(Position);
                        Position = GetMove(FieldSeekDirection::Up);
                        carrotField->SetCarrot(Position);
                        Brain.CarrotTaked();
                        carrotIsFinded = true;
                        break;
                    case CarrotField::FieldType::Shrub:
                    case CarrotField::FieldType::Cursor:
                    case CarrotField::FieldType::Hole:
                        break;
                    case CarrotField::FieldType::Grass:
                        //if (!isVisited(GetMove(FieldSeekDirection::Up)));
                            changePos.push_back(FieldSeekDirection::Up);
                        break;
                }
            }

            if (!carrotIsFinded) {
                switch (GetFieldType(carrotField, FieldSeekDirection::Down)) {
                    case CarrotField::FieldType::Carrot:
                        //setVisited(Position);
                        Position = GetMove(FieldSeekDirection::Down);
                        carrotField->SetCarrot(Position);
                        Brain.CarrotTaked();
                        carrotIsFinded = true;
                        break;
                    case CarrotField::FieldType::Shrub:
                    case CarrotField::FieldType::Cursor:
                    case CarrotField::FieldType::Hole:
                        break;
                    case CarrotField::FieldType::Grass:
                        //if (!isVisited(GetMove(FieldSeekDirection::Down)));
                            changePos.push_back(FieldSeekDirection::Down);
                        break;
                }
            }

            if (!carrotIsFinded) {
                //setVisited(Position);
                Position = GetMove(changePos[std::rand() % changePos.size()]);
            }
        }
        if (!Brain.iAmIsActive()) {
            switch (GetFieldType(carrotField, FieldSeekDirection::Left)) {
                case CarrotField::FieldType::Carrot:
                case CarrotField::FieldType::Shrub:
                case CarrotField::FieldType::Cursor:
                    break;
                case CarrotField::FieldType::Grass:
                    changePos.push_back(FieldSeekDirection::Left);
                    break;
                case CarrotField::FieldType::Hole:
                    Position = GetMove(FieldSeekDirection::Left);
                    Brain.CarrotDropped();
                    break;
            }

            switch (GetFieldType(carrotField, FieldSeekDirection::Right)) {
                case CarrotField::FieldType::Carrot:
                case CarrotField::FieldType::Shrub:
                case CarrotField::FieldType::Cursor:
                    break;
                case CarrotField::FieldType::Grass:
                    changePos.push_back(FieldSeekDirection::Right);
                    break;
                case CarrotField::FieldType::Hole:
                    Position = GetMove(FieldSeekDirection::Right);
                    Brain.CarrotDropped();
                    break;
            }

            switch (GetFieldType(carrotField, FieldSeekDirection::Up)) {
                case CarrotField::FieldType::Carrot:
                case CarrotField::FieldType::Shrub:
                case CarrotField::FieldType::Cursor:
                    break;
                case CarrotField::FieldType::Grass:
                    changePos.push_back(FieldSeekDirection::Up);
                    break;
                case CarrotField::FieldType::Hole:
                    Position = GetMove(FieldSeekDirection::Up);
                    Brain.CarrotDropped();
                    break;
            }

            switch (GetFieldType(carrotField, FieldSeekDirection::Down)) {
                case CarrotField::FieldType::Carrot:
                case CarrotField::FieldType::Shrub:
                case CarrotField::FieldType::Cursor:
                    break;
                case CarrotField::FieldType::Grass:
                    changePos.push_back(FieldSeekDirection::Down);
                    break;
                case CarrotField::FieldType::Hole:
                    Position = GetMove(FieldSeekDirection::Down);
                    Brain.CarrotDropped();
                    break;
            }

            if (!Brain.iAmIsActive()) {
                Position = FindClosestPoint(changePos, Hole);
            }
        }
    }

    /// Узнать, где кролик
    QPoint GetPosition() {
        return Position;
    }
};

#endif // BUNNYMOVEMENT_H
