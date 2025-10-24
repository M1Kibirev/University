#ifndef BUNNY_H
#define BUNNY_H

#include "brain.h"
#include "carrotField.h"
#include "geometry.h"

#include <QStack>
#include <QPoint>

class Bunny
{
private:
    const unsigned FIELD_SCALE = 20;

    Brain* brain;
    CarrotField* carrotField;

    QPoint position;
    QPoint target;
    QPoint fieldSize;

    bool isRunAway = false;

    QPoint toScale(QPoint pos) {
        //qDebug() << "Bunny.toScale!";
        return QPoint(pos.x() / FIELD_SCALE, pos.y() / FIELD_SCALE);
    }

public:
    Bunny(QPoint posBunny, CarrotField* cF, QPoint maxPos)
        : carrotField(cF) {
        //qDebug() << "Bunny.Bunny!";

        brain = new Brain();

        position = toScale(posBunny);
        fieldSize = toScale(maxPos);

        brain->pushState(std::bind(&Bunny::findCarrot, this));
    }

    void findCarrot() {
        //qDebug() << "Bunny.findCarrot!";
        if (!carrotField->isEmpty())
            target = carrotField->getCarrot(position);
        else
            target = carrotField->getHome();

        if (distance(target, position) <= 2) {
            if (carrotField->isCarrot(target))
                carrotField->setCarrot(target);
            brain->pushState(std::bind(&Bunny::goHome, this));
        }

        if (distance(carrotField->getCursor(), position) <= 10) {
            brain->pushState(std::bind(&Bunny::runAway, this));
            isRunAway = true;
        }
    }

    void goHome() {
        //qDebug() << "Bunny.goHome!";
        target = carrotField->getHome();

        if (distance(carrotField->getHome(), position) <= 2) {
            brain->popState();
        }

        if (distance(carrotField->getCursor(), position) <= 10) {
            brain->pushState(std::bind(&Bunny::runAway, this));
            isRunAway = true;
        }
    }

    void runAway() {
        target = carrotField->getCursor();

        //qDebug() << "Bunny.runAway!";
        if (distance(carrotField->getCursor(), position) > 10) {
            brain->popState();
            isRunAway = false;
        }
    }

    void update() {
        //qDebug() << "Bunny.update!";
        brain->update();
        move();
    }

    void move() {
        //qDebug() << "Bunny.move!";

        if (!isRunAway) {
            int x = position.x();
            int y = position.y();

            if (x < target.x()) {
                x += 1;
            } else if (x > target.x()) {
                x -= 1;
            }

            if (y < target.y()) {
                y += 1;
            } else if (y > target.y()) {
                y -= 1;
            }

            position.setX(x);
            position.setY(y);
        }
        else {
            int x = position.x();
            int y = position.y();

            if (x < target.x() && x > 0) {
                x -= 1;
            } else if (x > carrotField->getCursor().x() && x < fieldSize.x() - 1) {
                //qDebug() << "x" << x;
                //qDebug() << "fieldSize.x()" << fieldSize.x();
                x += 1;
            }

            if (y < target.y() && y > 0) {
                y -= 1;
            } else if (y > carrotField->getCursor().y() && y < fieldSize.y() - 1) {
                y += 1;
            }

            position.setX(x);
            position.setY(y);
        }
    }

    QPoint getPosition() {
        //qDebug() << "Bunny.getPosition!";
        //qDebug() << position;
        return position;
    }
};

#endif // BUNNY_H
