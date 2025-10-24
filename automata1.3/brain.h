#ifndef BRAIN_H
#define BRAIN_H

#include <QStack>
#include <QMainWindow>

#include <functional>

using Func = std::function<void()>;

class Brain
{
private:
    QStack<Func> states;

public:
    Brain() = default;

    void update() {
        //qDebug() << "Brain.update!";
        Func func = getState();
        if (func) {
            func();
        }
    }

    void pushState(Func func) {
        //qDebug() << "Brain.pushState!";
        states.push(func);
        //qDebug() << "Brain.pushState?";
    }

    void popState() {
        //qDebug() << "Brain.popState!";
        if (!states.empty()) {
            states.pop();
        }
    }

    Func getState() const {
        //qDebug() << "Brain.getState!";
        return !states.empty() ? states.top() : Func();
    }
};


#endif // BRAIN_H
