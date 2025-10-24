#ifndef CARROTFIELD_H
#define CARROTFIELD_H

#include <QPoint>
#include <QVector>
#include <QMainWindow>

class CarrotField
{
private:
    const unsigned FIELD_SCALE = 20;

    QPoint cursor;
    QPoint home;
    QPoint fieldSize;
    QVector<QPoint> carrots;

    QPoint toScale(QPoint pos) {
        return QPoint(pos.x() / FIELD_SCALE, pos.y() / FIELD_SCALE);
    }

public:
    /// Параметры в натуральную величину
    CarrotField(QPoint homePos, QPoint maxPos) {
        home = toScale(homePos);
        fieldSize = toScale(maxPos);
    }

    /// Параметр в натуральную величину
    void setCursor(QPoint cursorPos) {
        cursor = toScale(cursorPos);
    }

    /// Вовзращаемый в локальную величину
    QPoint getCursor() {
        return cursor;
    }

    void setCarrot(QPoint pos) {
        if (!carrots.contains(pos))
            carrots.append(pos);
        else
            carrots.removeOne(pos);
    }

    /// Параметр в локальную величину
    /// Вовзращаемый в локальную величину
    QPoint getCarrot(QPoint bunnyPos) {
        if (!carrots.empty()) {
            QPoint closestCarrot;
            double minDistance = std::numeric_limits<double>::max();

            for (const QPoint& carrot : carrots) {
                double distance = std::sqrt(std::pow(carrot.x() - bunnyPos.x(), 2) +
                                            std::pow(carrot.y() - bunnyPos.y(), 2));

                if (distance < minDistance) {
                    minDistance = distance;
                    closestCarrot = carrot;
                }
            }
            //qDebug() << "getCarrot" << closestCarrot;
            return closestCarrot;
        }
        else {
            return QPoint(-1, -1);
        }
    }

    bool isCarrot(QPoint carrotPos) {
        return carrots.contains(carrotPos);
    }

    /// Вовзращаемый в локальную величину
    QPoint getHome() {
        return home;
    }

    /// Параметр в локальную величину
    unsigned getValue(QPoint pos) {
        if (carrots.contains(pos))
            return 0;
        else if (getHome() == pos)
            return 1;
        else if (getCursor() == pos)
            return 2;
        else
            return 3;
    }

    bool isEmpty() {
        return carrots.empty();
    }
};

#endif // CARROTFIELD_H
